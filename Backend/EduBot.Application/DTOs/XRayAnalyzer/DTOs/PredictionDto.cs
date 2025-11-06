namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class PredictionDto
    {

        public int Id { get; set; }
        public string Class { get; set; } = "";
        public float Confidence { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double? Width { get; set; }
        public double? Height { get; set; }

        public int? ToothId { get; set; }

    }
}
