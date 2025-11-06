namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class UnifiedAnalysisResponse
    {
        public List<PredictionDto> Predictions { get; set; }
        public List<ToothDto> ToothDetections { get; set; }
        public ImageInfo OriginalImageInfo { get; set; }
        public TreatmentPlanResponse TreatmentPlan { get; set; }
    }
}
