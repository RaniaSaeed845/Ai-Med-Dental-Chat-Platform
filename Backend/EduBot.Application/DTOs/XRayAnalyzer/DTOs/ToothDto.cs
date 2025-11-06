namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class ToothDto
    {
        public int ToothId { get; set; }
        public string ToothName { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public float Confidence { get; set; } = 0.1f;
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
