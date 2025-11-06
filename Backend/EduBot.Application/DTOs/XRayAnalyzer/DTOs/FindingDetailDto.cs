using System.Text.Json.Serialization;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class FindingDetailDto
    {
        [JsonPropertyName("class")]
        public string Class { get; set; }

        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }

        public int? ToothId { get; set; }
    }
}
