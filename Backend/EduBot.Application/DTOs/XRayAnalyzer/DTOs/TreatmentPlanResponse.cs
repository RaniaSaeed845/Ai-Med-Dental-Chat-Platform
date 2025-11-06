namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TreatmentPlanResponse
    {
        public List<AffectedAreaDto> TreatmentPlan { get; set; }
        public string GeneralRecommendations { get; set; }
        public string Disclaimer { get; set; } = "This treatment plan is AI-generated and should be verified by a licensed dentist.";
    }
}

