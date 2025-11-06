//using DentalXrayAPI.Interfaces;
//using DentalXrayAPI.Models.DTOs; // تأكد من أن هذا يحتوي على TreatmentPlanRequest و DiagnosisClusterDto
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Logging; // إضافة Logger لتسجيل المعلومات
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace DentalXrayAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TreatmentController : ControllerBase
//    {
//        private readonly IDiagnosisClusteringService _clusteringService;
//        private readonly ITreatmentPlanner _treatmentPlanner;
//        private readonly ILogger<TreatmentController> _logger;

//        // 1. حقن (Inject) كلتا الخدمتين: خدمة التجميع وخدمة التخطيط
//        public TreatmentController(
//            IDiagnosisClusteringService clusteringService,
//            ITreatmentPlanner treatmentPlanner,
//            ILogger<TreatmentController> logger)
//        {
//            _clusteringService = clusteringService;
//            _treatmentPlanner = treatmentPlanner;
//            _logger = logger;
//        }

//        [HttpPost("plan")]
//        public async Task<IActionResult> GeneratePlan([FromBody] TreatmentPlanRequest req, CancellationToken ct)
//        {
//            // التحقق من المدخلات
//            if (req?.Predictions == null || !req.Predictions.Any())
//            {
//                _logger.LogWarning("GeneratePlan called with no predictions.");
//                return BadRequest(new { message = "Predictions list cannot be null or empty." });
//            }

//            try
//            {
//                // --- الخطوة 1: تجميع التشخيصات ---
//                _logger.LogInformation("Starting diagnosis clustering for {PredictionCount} predictions.", req.Predictions.Count);
//                var clusters = _clusteringService.ClusterDetections(req.Predictions);

//                // إذا لم ينتج عن التجميع أي مجموعات (قد تكون كل النقاط ضوضاء)
//                if (clusters == null || !clusters.Any())
//                {
//                    _logger.LogInformation("Clustering resulted in no clusters. Returning an empty plan.");
//                    // يمكنك إرجاع خطة فارغة أو رسالة مناسبة
//                    return Ok(new TreatmentPlanResponse { Disclaimer = "No clinically significant groupings of findings were detected." });
//                }
//                _logger.LogInformation("Clustering successful. Found {ClusterCount} clusters.", clusters.Count);


//                // --- الخطوة 2: إنشاء خطة العلاج باستخدام المجموعات ---
//                _logger.LogInformation("Generating treatment plan from clusters.");
//                var result = await _treatmentPlanner.GeneratePlanAsync(clusters, req.PatientAgeGroup, req.Notes, ct);

//                if (result == null)
//                {
//                    _logger.LogError("Treatment planner returned a null result after successful clustering.");
//                    return StatusCode(500, new { message = "Failed to generate treatment plan from AI service." });
//                }

//                _logger.LogInformation("Successfully generated treatment plan.");
//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                // تسجيل الخطأ بالتفصيل للمساعدة في تصحيحه
//                _logger.LogError(ex, "An unexpected error occurred in the GeneratePlan endpoint.");
//                return StatusCode(500, new { message = "An unexpected error occurred while processing the request.", details = ex.Message });
//            }
//        }
//    }
//}
