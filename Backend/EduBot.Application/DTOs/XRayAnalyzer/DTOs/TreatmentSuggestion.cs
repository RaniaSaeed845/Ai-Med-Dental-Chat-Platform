namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TreatmentSuggestion
    {
        public string Condition { get; set; } = "";
        public string Assessment { get; set; } = "";
        public List<string> Suggestions { get; set; } = new();
        public List<string> Priority { get; set; }
    }
}
