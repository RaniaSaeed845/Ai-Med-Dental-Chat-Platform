using System.Text.Json.Serialization;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TeethPlacePrediction
    {
        [JsonPropertyName("x")] public double X { get; set; }
        [JsonPropertyName("y")] public double Y { get; set; }
        [JsonPropertyName("width")] public double Width { get; set; }
        [JsonPropertyName("height")] public double Height { get; set; }
        [JsonPropertyName("class")] public string ClassName { get; set; }
        [JsonPropertyName("confidence")] public float Confidence { get; set; }

    }
}
