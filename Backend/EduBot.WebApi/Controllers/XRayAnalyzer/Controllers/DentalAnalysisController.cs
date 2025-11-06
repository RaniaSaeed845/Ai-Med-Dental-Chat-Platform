using EduBot.Application.Interfaces;
using EduBot.Application.DTOs;
using EduBot.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using EduBot.Domain.Services.XRayAnalyzer.Services;
using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using ImageInfo = EduBot.Application.DTOs.XRayAnalyzer.DTOs.ImageInfo;

[ApiController]
[Route("api/analysis")]
public class DentalAnalysisController : ControllerBase
{
    private readonly IProblemDetectionService _problemDetectionService;
    private readonly IToothLocalizationService _toothLocalizationService;
    private readonly ToothAssociationService _associationService;
    private readonly IDiagnosisClusteringService _clusteringService;
    private readonly ITreatmentPlanner _treatmentPlanner;
    private readonly ILogger<DentalAnalysisController> _logger;

    public DentalAnalysisController(
        IProblemDetectionService problemDetectionService,
        IToothLocalizationService toothLocalizationService,
        ToothAssociationService associationService,
        IDiagnosisClusteringService clusteringService,
        ITreatmentPlanner treatmentPlanner,
        ILogger<DentalAnalysisController> logger)
    {
        _problemDetectionService = problemDetectionService;
        _toothLocalizationService = toothLocalizationService;
        _associationService = associationService;
        _clusteringService = clusteringService;
        _treatmentPlanner = treatmentPlanner;
        _logger = logger;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeImage([FromForm] AnalysisRequest request, CancellationToken ct)
    {
        if (request.Image == null || request.Image.Length == 0)
        {
            return BadRequest("Image file is required.");
        }

        _logger.LogInformation("Starting image analysis for image: {FileName} with confidence: {Confidence}, symptoms: {Symptoms}",
            request.Image.FileName, request.ConfidenceThreshold, request.Symptoms);

        using var memoryStream = new MemoryStream();
        await request.Image.CopyToAsync(memoryStream, ct);

        var problemStream = new MemoryStream(memoryStream.ToArray());
        var toothStream = new MemoryStream(memoryStream.ToArray());

        var problemTask = _problemDetectionService.DetectProblemsAsync(problemStream, request.ConfidenceThreshold, ct);
        var toothTask = _toothLocalizationService.DetectTeethAsync(toothStream, 0.1f, ct);

        await Task.WhenAll(problemTask, toothTask);

        var problemDetections = (await problemTask).Cast<PredictionDto>().ToList();
        var allToothDetections = await toothTask;
        _logger.LogInformation("Initially detected {ProblemCount} problems and {ToothCount} raw tooth detections.",
            problemDetections.Count, allToothDetections.Count);

        var cleanDetections = new List<ToothDto>();
        var allSorted = allToothDetections.OrderByDescending(t => t.Confidence).ToList();
        while (allSorted.Any())
        {
            var anchor = allSorted.First();
            cleanDetections.Add(anchor);
            allSorted.Remove(anchor);
            allSorted.RemoveAll(other => CalculateIoU(anchor, other) > 0.4);
        }
        _logger.LogInformation("Filtered down to {CleanCount} unique spatial detections using NMS.", cleanDetections.Count);

        var correctedDetections = new List<ToothDto>();
        if (cleanDetections.Any())
        {
            var averageY = cleanDetections.Average(t => t.Y);
            var upperJawTeeth = cleanDetections.Where(t => t.Y < averageY).OrderBy(t => t.X).ToList();
            var lowerJawTeeth = cleanDetections.Where(t => t.Y >= averageY).OrderByDescending(t => t.X).ToList();

            for (int i = 0; i < upperJawTeeth.Count; i++)
            {
                var originalTooth = upperJawTeeth[i];
                var newId = i + 1;
                correctedDetections.Add(new ToothDto
                {
                    X = originalTooth.X,
                    Y = originalTooth.Y,
                    Width = originalTooth.Width,
                    Height = originalTooth.Height,
                    Confidence = originalTooth.Confidence,
                    ToothId = newId,
                    ToothName = newId.ToString()
                });
            }
            _logger.LogInformation("Corrected Upper Jaw (L->R): {TeethIds}",
                string.Join(", ", correctedDetections.Where(t => t.ToothId <= 16).Select(t => t.ToothId)));

            for (int i = 0; i < lowerJawTeeth.Count; i++)
            {
                var originalTooth = lowerJawTeeth[i];
                var newId = i + 17;
                correctedDetections.Add(new ToothDto
                {
                    X = originalTooth.X,
                    Y = originalTooth.Y,
                    Width = originalTooth.Width,
                    Height = originalTooth.Height,
                    Confidence = originalTooth.Confidence,
                    ToothId = newId,
                    ToothName = newId.ToString()
                });
            }
            _logger.LogInformation("Corrected Lower Jaw (R->L): {TeethIds}",
                string.Join(", ", correctedDetections.Where(t => t.ToothId > 16).Select(t => t.ToothId)));
        }
        _logger.LogInformation("Finished re-numbering. Final count: {FinalCount}", correctedDetections.Count);

        _associationService.AssociateDetectionsToTeeth(problemDetections, correctedDetections);

        memoryStream.Position = 0;
        using var image = Image.Load(memoryStream);
        var analysisResponse = new AnalysisResponse
        {
            Predictions = problemDetections,
            OriginalImageInfo = new ImageInfo { Width = image.Width, Height = image.Height },
            ToothDetections = correctedDetections
        };

        _logger.LogInformation("Image analysis complete. Sending {ToothCount} corrected tooth detections to the frontend.",
            correctedDetections.Count);
        return Ok(analysisResponse);
    }

    [HttpPost("treatment-plan")]
    public async Task<IActionResult> GenerateTreatmentPlan([FromBody] TreatmentPlanRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Starting treatment plan generation with {ProblemCount} problem detections and {ToothCount} tooth detections.",
            request.Predictions?.Count ?? 0, request.ToothDetections?.Count ?? 0);

        if (request.Predictions == null || request.ToothDetections == null)
        {
            return BadRequest("Predictions and tooth detections are required.");
        }

        var clusters = _clusteringService.ClusterDetections(request.Predictions);
        var treatmentPlan = await _treatmentPlanner.GeneratePlanAsync(
            clusters,
            request.ToothDetections,
            request.Symptoms,
            request.MedicalHistory,
            request.PatientAge,
            request.OralHygieneStatus,
            ct);

        var treatmentPlanResponse = new TreatmentPlanResponse
        {
            TreatmentPlan = treatmentPlan.TreatmentPlan,
            Disclaimer = treatmentPlan.Disclaimer
        };

        _logger.LogInformation("Treatment plan generation complete. Sending {PlanCount} treatment areas.",
            treatmentPlan.TreatmentPlan?.Count ?? 0);
        return Ok(treatmentPlanResponse);
    }

    [HttpPost("analyze-and-plan")]
    public async Task<IActionResult> AnalyzeAndCreatePlan([FromForm] AnalysisRequest request, CancellationToken ct)
    {
        if (request.Image == null || request.Image.Length == 0)
        {
            return BadRequest("Image file is required.");
        }

        _logger.LogInformation("Starting full analysis for image: {FileName} with confidence: {Confidence}, symptoms: {Symptoms}",
            request.Image.FileName, request.ConfidenceThreshold, request.Symptoms);

        using var memoryStream = new MemoryStream();
        await request.Image.CopyToAsync(memoryStream, ct);

        var problemStream = new MemoryStream(memoryStream.ToArray());
        var toothStream = new MemoryStream(memoryStream.ToArray());

        var problemTask = _problemDetectionService.DetectProblemsAsync(problemStream, request.ConfidenceThreshold, ct);
        var toothTask = _toothLocalizationService.DetectTeethAsync(toothStream, 0.1f, ct);

        await Task.WhenAll(problemTask, toothTask);

        var problemDetections = (await problemTask).Cast<PredictionDto>().ToList();
        var allToothDetections = await toothTask;
        _logger.LogInformation("Initially detected {ProblemCount} problems and {ToothCount} raw tooth detections.",
            problemDetections.Count, allToothDetections.Count);

        var cleanDetections = new List<ToothDto>();
        var allSorted = allToothDetections.OrderByDescending(t => t.Confidence).ToList();
        while (allSorted.Any())
        {
            var anchor = allSorted.First();
            cleanDetections.Add(anchor);
            allSorted.Remove(anchor);
            allSorted.RemoveAll(other => CalculateIoU(anchor, other) > 0.4);
        }
        _logger.LogInformation("Filtered down to {CleanCount} unique spatial detections using NMS.", cleanDetections.Count);

        var correctedDetections = new List<ToothDto>();
        if (cleanDetections.Any())
        {
            var averageY = cleanDetections.Average(t => t.Y);
            var upperJawTeeth = cleanDetections.Where(t => t.Y < averageY).OrderBy(t => t.X).ToList();
            var lowerJawTeeth = cleanDetections.Where(t => t.Y >= averageY).OrderByDescending(t => t.X).ToList();

            for (int i = 0; i < upperJawTeeth.Count; i++)
            {
                var originalTooth = upperJawTeeth[i];
                var newId = i + 1;
                correctedDetections.Add(new ToothDto
                {
                    X = originalTooth.X,
                    Y = originalTooth.Y,
                    Width = originalTooth.Width,
                    Height = originalTooth.Height,
                    Confidence = originalTooth.Confidence,
                    ToothId = newId,
                    ToothName = newId.ToString()
                });
            }
            _logger.LogInformation("Corrected Upper Jaw (L->R): {TeethIds}",
                string.Join(", ", correctedDetections.Where(t => t.ToothId <= 16).Select(t => t.ToothId)));

            for (int i = 0; i < lowerJawTeeth.Count; i++)
            {
                var originalTooth = lowerJawTeeth[i];
                var newId = i + 17;
                correctedDetections.Add(new ToothDto
                {
                    X = originalTooth.X,
                    Y = originalTooth.Y,
                    Width = originalTooth.Width,
                    Height = originalTooth.Height,
                    Confidence = originalTooth.Confidence,
                    ToothId = newId,
                    ToothName = newId.ToString()
                });
            }
            _logger.LogInformation("Corrected Lower Jaw (R->L): {TeethIds}",
                string.Join(", ", correctedDetections.Where(t => t.ToothId > 16).Select(t => t.ToothId)));
        }
        _logger.LogInformation("Finished re-numbering. Final count: {FinalCount}", correctedDetections.Count);

        _associationService.AssociateDetectionsToTeeth(problemDetections, correctedDetections);
        var clusters = _clusteringService.ClusterDetections(problemDetections);

        var treatmentPlan = await _treatmentPlanner.GeneratePlanAsync(
            clusters,
            correctedDetections,
            request.Symptoms,
            request.MedicalHistory,
            request.PatientAge,
            request.OralHygieneStatus,
            ct);

        memoryStream.Position = 0;
        using var image = Image.Load(memoryStream);
        var unifiedResponse = new UnifiedAnalysisResponse
        {
            Predictions = problemDetections,
            OriginalImageInfo = new ImageInfo { Width = image.Width, Height = image.Height },
            TreatmentPlan = treatmentPlan,
            ToothDetections = correctedDetections
        };

        _logger.LogInformation("Full analysis and planning complete. Sending {ToothCount} corrected tooth detections to the frontend.",
            correctedDetections.Count);
        return Ok(unifiedResponse);
    }

    private static double CalculateIoU(ToothDto boxA, ToothDto boxB)
    {
        double xA = Math.Max(boxA.X, boxB.X);
        double yA = Math.Max(boxA.Y, boxB.Y);
        double xB = Math.Min(boxA.X + boxA.Width, boxB.X + boxB.Width);
        double yB = Math.Min(boxA.Y + boxA.Height, boxB.Y + boxB.Height);
        double intersectionArea = Math.Max(0, xB - xA) * Math.Max(0, yB - yA);
        double boxAArea = boxA.Width * boxA.Height;
        double boxBArea = boxB.Width * boxB.Height;
        double unionArea = boxAArea + boxBArea - intersectionArea;
        return unionArea > 0 ? intersectionArea / unionArea : 0;
    }
}