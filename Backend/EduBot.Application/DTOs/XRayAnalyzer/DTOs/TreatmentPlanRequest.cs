namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TreatmentPlanRequest
    {
        public string Symptoms { get; set; }
        public string MedicalHistory { get; set; }
        public int? PatientAge { get; set; }
        public string OralHygieneStatus { get; set; }
        public List<PredictionDto> Predictions { get; set; } = new();
        public List<ToothDto> ToothDetections { get; set; }
    }
}
