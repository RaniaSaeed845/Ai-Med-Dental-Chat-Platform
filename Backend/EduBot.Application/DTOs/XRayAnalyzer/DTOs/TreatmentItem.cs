namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TreatmentItem
    {
        public int PredictionId { get; set; } 
        public string Diagnosis { get; set; } = "";
        public string Plan { get; set; } = "";
        public IEnumerable<string>? Steps { get; set; }
        public List<string> Priority { get; set; } 
    }
}
