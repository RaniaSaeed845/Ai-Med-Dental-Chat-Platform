using System.Text.Json.Serialization;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class RoboflowResponse
    {
        [JsonPropertyName("predictions")]
        public List<TeethPlacePrediction> Predictions { get; set; }
    }
}
