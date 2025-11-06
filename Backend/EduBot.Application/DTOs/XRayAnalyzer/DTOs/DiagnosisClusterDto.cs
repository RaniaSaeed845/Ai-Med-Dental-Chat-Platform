namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class DiagnosisClusterDto
    {
        public int ClusterId { get; set; }
        public List<PredictionDto> Detections { get; set; } = new List<PredictionDto>();


        public (double X, double Y) GetCentroid()
        {
            if (Detections == null || !Detections.Any())
            {
                return (0, 0);
            }
            double avgX = Detections.Average(d => d.X);
            double avgY = Detections.Average(d => d.Y);
            return (avgX, avgY);
        }
    }
}
