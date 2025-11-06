using System.Text.Json;
using System.Text.Json.Serialization;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class TreatmentOptionDto
    {
        [JsonPropertyName("Treatment")]
        public string Treatment { get; set; }

        [JsonPropertyName("Pros")]
        public string Pros { get; set; }

        [JsonPropertyName("Cons")]
        public string Cons { get; set; }
    }

    public class TreatmentOptionsConverter : JsonConverter<List<TreatmentOptionDto>>
    {
        public override List<TreatmentOptionDto> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                return JsonSerializer.Deserialize<List<TreatmentOptionDto>>(ref reader, options) ?? new List<TreatmentOptionDto>();
            }
            else if (reader.TokenType == JsonTokenType.String)
            {
                var value = reader.GetString();
                if (string.IsNullOrWhiteSpace(value))
                    return new List<TreatmentOptionDto>();

                var parts = value
                    .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => new TreatmentOptionDto { Treatment = s, Pros = "Not specified", Cons = "Not specified" })
                    .ToList();

                return parts.Count > 0 ? parts : new List<TreatmentOptionDto> { new TreatmentOptionDto { Treatment = value, Pros = "Not specified", Cons = "Not specified" } };
            }

            throw new JsonException("Unexpected JSON for TreatmentOptions");
        }

        public override void Write(Utf8JsonWriter writer, List<TreatmentOptionDto> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}