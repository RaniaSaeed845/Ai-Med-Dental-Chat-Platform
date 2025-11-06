namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class AnalysisResponse
    {
        public List<PredictionDto> Predictions { get; set; }
        public ImageInfo OriginalImageInfo { get; set; }
        public List<ToothDto> ToothDetections { get; set; }
    }
}
