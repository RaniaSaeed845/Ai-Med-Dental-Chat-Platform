using System.Text.Json;
using System.Text.Json.Serialization;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class AffectedAreaDto
    {
        [JsonPropertyName("AreaDescription")]
        public string AreaDescription { get; set; }

        [JsonPropertyName("Findings")]
        [JsonConverter(typeof(FindingsConverter))]
        public List<FindingDetailDto> Findings { get; set; } = new();

        [JsonPropertyName("Assessment")]
        public string Assessment { get; set; }

        [JsonPropertyName("Severity")]
        public string Severity { get; set; } // e.g., Superficial, Deep, Moderate

        [JsonPropertyName("TreatmentOptions")]
        [JsonConverter(typeof(TreatmentOptionsConverter))]
        public List<TreatmentOptionDto> TreatmentOptions { get; set; } = new();

        [JsonPropertyName("Priority")]
        public string Priority { get; set; }

        [JsonPropertyName("FollowUp")]
        public string FollowUp { get; set; }

        [JsonPropertyName("Explanation")]
        public string Explanation { get; set; }

        [JsonPropertyName("ToothId")]
        public int? ToothId { get; set; }
    }

    public class FindingsConverter : JsonConverter<List<FindingDetailDto>>
    {
        public override List<FindingDetailDto> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                return JsonSerializer.Deserialize<List<FindingDetailDto>>(ref reader, options);
            }
            else if (reader.TokenType == JsonTokenType.String)
            {
                string value = reader.GetString();
                return new List<FindingDetailDto>
                {
                    new FindingDetailDto { Class = value, Confidence = 0 }
                };
            }

            throw new JsonException("Unexpected JSON for Findings");
        }

        public override void Write(Utf8JsonWriter writer, List<FindingDetailDto> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }

    public class SuggestionsConverter : JsonConverter<List<string>>
    {
        public override List<string> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                // الحالة الطبيعية: مصفوفة نصوص
                return JsonSerializer.Deserialize<List<string>>(ref reader, options) ?? new List<string>();
            }
            else if (reader.TokenType == JsonTokenType.String)
            {
                // fallback: Gemini رجّع string طويل فيه نقاط مرقمة
                var value = reader.GetString();
                if (string.IsNullOrWhiteSpace(value))
                    return new List<string>();

                // نقسم الـ string على "1." / "2." / "•" / newline
                var parts = value
                    .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();

                return parts.Count > 0 ? parts : new List<string> { value };
            }

            throw new JsonException("Unexpected JSON for Suggestions");
        }

        public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }

}
