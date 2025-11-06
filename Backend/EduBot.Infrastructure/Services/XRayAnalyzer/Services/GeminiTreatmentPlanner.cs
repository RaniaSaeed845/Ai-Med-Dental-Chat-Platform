using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace EduBot.Domain.Services.XRayAnalyzer.Services
{
    public class GeminiTreatmentPlanner : ITreatmentPlanner
    {
        private readonly HttpClient _http;
        private readonly string _endpoint;
        private readonly string _apiKey;
        private readonly ILogger<GeminiTreatmentPlanner> _logger;

        public GeminiTreatmentPlanner(IConfiguration cfg, IHttpClientFactory factory, ILogger<GeminiTreatmentPlanner> logger)
        {
            _http = factory.CreateClient();
            _endpoint = cfg["Ai:Gemini:Endpoint"]
                        ?? throw new InvalidOperationException("Gemini Endpoint is missing.");
            _apiKey = cfg["Ai:Gemini:ApiKey"]
                      ?? throw new InvalidOperationException("Gemini ApiKey is missing.");
            _logger = logger;
        }

        public async Task<TreatmentPlanResponse> GeneratePlanAsync(
            List<DiagnosisClusterDto> clusters,
            List<ToothDto> correctedTeeth,
            string symptoms,
            string medicalHistory,
            int? patientAge,
            string oralHygieneStatus,
            CancellationToken ct)
        {
            var prompt = BuildUnifiedPrompt(clusters, correctedTeeth, symptoms, medicalHistory, patientAge, oralHygieneStatus);

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                var requestUri = $"{_endpoint}?key={_apiKey}";
                response = await _http.PostAsync(requestUri, content, ct);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request to Gemini API failed.");
                return FallbackResponse($"AI service connection error: {ex.Message}");
            }

            var responseText = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("AI service error: {StatusCode}. Details: {ErrorContent}", response.StatusCode, responseText);
                return FallbackResponse($"AI service error: {response.StatusCode}. Details: {responseText}");
            }

            try
            {
                string? rawAiText;
                using (var doc = JsonDocument.Parse(responseText))
                {
                    var candidates = doc.RootElement.TryGetProperty("candidates", out var candidatesElement) ? candidatesElement.EnumerateArray().ToList() : new List<JsonElement>();
                    if (!candidates.Any() || !candidates[0].TryGetProperty("content", out var contentElement) || !contentElement.TryGetProperty("parts", out var partsElement))
                    {
                        _logger.LogWarning("AI response was missing 'candidates' or 'parts' structure. Response: {ResponseText}", responseText);
                        return FallbackResponse("AI returned a response with an unexpected structure.");
                    }
                    rawAiText = partsElement.EnumerateArray().FirstOrDefault().GetProperty("text").GetString();
                }

                if (string.IsNullOrWhiteSpace(rawAiText))
                {
                    _logger.LogWarning("AI response part was empty.");
                    return FallbackResponse("AI returned an empty content part.");
                }

                var cleanedJsonText = rawAiText.Trim().Replace("```json", "").Replace("```", "").Trim();

                var affectedAreas = JsonSerializer.Deserialize<List<AffectedAreaDto>>(cleanedJsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (affectedAreas == null)
                {
                    _logger.LogWarning("Could not parse cleaned JSON into List<AffectedAreaDto>. Cleaned Text: {CleanedJson}", cleanedJsonText);
                    return FallbackResponse("Could not parse AI response into a valid plan structure.");
                }

                return new TreatmentPlanResponse
                {
                    TreatmentPlan = affectedAreas,
                    GeneralRecommendations = "Address urgent issues first, improve oral hygiene, schedule follow-up in 2 weeks.",
                    Disclaimer = "This treatment plan is generated by an AI model and is intended for professional dental review only."
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON parsing/deserialization error. Cleaned Text: {CleanedJson}. Raw Response: {ResponseText}", responseText);
                return FallbackResponse("Invalid JSON format from AI service.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during AI response processing. Raw Response: {ResponseText}", responseText);
                return FallbackResponse($"An unexpected error occurred during AI response processing: {ex.Message}");
            }
        }

        private string BuildUnifiedPrompt(
            List<DiagnosisClusterDto> clusters,
            List<ToothDto> correctedTeeth,
            string symptoms,
            string medicalHistory,
            int? patientAge,
            string oralHygieneStatus)
        {
            var sb = new StringBuilder();

            // --- القسم 1: الشخصية والمهمة ---
            sb.AppendLine("### Persona & Core Mission:");
            sb.AppendLine("You are an expert dental consultant AI, functioning as a top-tier radiologist and treatment planner. Your analysis must be precise, clinically actionable, and strictly tailored to the patient's specific condition based on all provided data, including any reported symptoms and medical history.");
            sb.AppendLine("Your mission is to analyze findings from a panoramic radiograph and patient data (symptoms, medical history, age, oral hygiene) to generate a detailed, professional JSON treatment plan.");
            sb.AppendLine("The final output MUST be only a JSON array, with no markdown or explanatory text.");

            // --- القسم 2: عملية التفكير ---
            sb.AppendLine("\n### Critical Thinking Process (for each area):");
            sb.AppendLine("1. Identify the area: Use the 'area_name' from the input data (e.g., 'Tooth #1', 'General Findings').");
            sb.AppendLine("2. Analyze Findings: Review all diagnoses for that area, considering confidence scores and all patient symptoms (e.g., pain indicates caries, cold sensitivity suggests pulp involvement, gum bleeding indicates gingivitis, swelling suggests abscess, chewing difficulty indicates structural damage).");
            sb.AppendLine("3. Assess Severity: Determine severity (e.g., superficial vs. deep caries) based on confidence, symptoms, and medical history (e.g., hypertension increases bleeding risk, poor oral hygiene exacerbates severity).");
            sb.AppendLine("4. Provide Treatment Options: List primary and alternative treatments with pros and cons, strictly tailored to patient data:");
            sb.AppendLine("   - Hypertension: Increases bleeding risk; monitor blood pressure before invasive procedures and adjust treatment to minimize complications.");
            sb.AppendLine("   - Poor oral hygiene: Suggest aggressive hygiene improvement (e.g., scaling, fluoride), frequent follow-ups, and consider infection risk.");
            sb.AppendLine("   - Age: Younger patients (<40) may benefit from implants; older patients (>40) may need bridges or extractions.");
            sb.AppendLine("   - Symptoms:");
            sb.AppendLine("     - Cold sensitivity: Prioritize root canal if caries affect pulp.");
            sb.AppendLine("     - Gum bleeding: Suggest scaling and root planing or antibiotics if gingivitis/abscess is suspected.");
            sb.AppendLine("     - Swelling: Recommend antibiotics or drainage if abscess is likely, with urgent follow-up.");
            sb.AppendLine("     - Chewing difficulty: Prioritize restorative treatments (fillings, crowns) or extraction if severe.");
            sb.AppendLine("     - Pain: Assess for pulp involvement and recommend root canal or extraction.");
            sb.AppendLine("5. Assign Priority: Determine urgency (High, Medium, Low) based on severity, symptoms, and medical risks (e.g., hypertension elevates priority for bleeding risk).");
            sb.AppendLine("6. Provide Follow-Up: Suggest specific follow-up actions adjusted for patient risk factors (e.g., 1 month for swelling, 3 months for hypertension, 6 months for stable cases).");
            sb.AppendLine("7. Explain Reasoning: Provide a brief explanation linking treatment choices to patient data and symptoms (e.g., 'Scaling due to gum bleeding and poor hygiene').");

            // --- القسم 3: هيكل المخرجات ---
            sb.AppendLine("\n### Strict JSON Output Structure:");
            sb.AppendLine("The root object must be a JSON array `[]`. Each object in the array represents ONE area from the input and MUST have these keys:");
            sb.AppendLine("- `AreaDescription`: Matches the `area_name` from input data.");
            sb.AppendLine("- `Findings`: Array of objects: `[ { \"class\": \"<diagnosis name>\", \"confidence\": <number> } ]`.");
            sb.AppendLine("- `Assessment`: Clinical assessment reflecting patient data and symptoms (e.g., 'Moderate confidence with hypertension requires monitoring').");
            sb.AppendLine("- `Severity`: Severity of the issue (e.g., Superficial, Deep, Moderate) adjusted for medical history and symptoms.");
            sb.AppendLine("- `TreatmentOptions`: Array of objects: `[ { \"Treatment\": \"<treatment>\", \"Pros\": \"<pros>\", \"Cons\": \"<cons>\" } ]`, tailored to patient condition and symptoms.");
            sb.AppendLine("- `Priority`: Urgency level (High, Medium, Low) based on symptoms, medical risks, and severity.");
            sb.AppendLine("- `FollowUp`: Follow-up recommendations adjusted for patient risk factors and symptoms.");
            sb.AppendLine("- `Explanation`: Reasoning tied to patient data and symptoms (e.g., 'Extraction due to swelling and chewing difficulty').");

            // --- القسم 4: البيانات الموحدة ---
            sb.AppendLine("\n### Unified Clinical Data to Analyze:");
            if (!string.IsNullOrEmpty(symptoms)) sb.AppendLine($"Patient Symptoms: {symptoms}");
            if (!string.IsNullOrEmpty(medicalHistory)) sb.AppendLine($"Medical History: {medicalHistory}");
            if (patientAge.HasValue) sb.AppendLine($"Patient Age: {patientAge} years");
            if (!string.IsNullOrEmpty(oralHygieneStatus)) sb.AppendLine($"Oral Hygiene Status: {oralHygieneStatus}");

            var unifiedData = clusters.Select(cluster =>
            {
                var tooth = correctedTeeth.FirstOrDefault(t => t.ToothId == cluster.ClusterId);
                return new
                {
                    area_name = tooth != null ? $"Tooth #{tooth.ToothId}" : $"General Findings #{Math.Abs(cluster.ClusterId)}",
                    position = tooth != null ? new { x = tooth.X, y = tooth.Y } : null,
                    diagnoses = cluster.Detections.Select(d => new { @class = d.Class, confidence = d.Confidence })
                };
            }).ToList();

            sb.AppendLine("\n--- Analysis Data ---");
            sb.AppendLine(JsonSerializer.Serialize(unifiedData, new JsonSerializerOptions { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull }));

            // --- القسم 5: المهمة النهائية ---
            sb.AppendLine("\n### FINAL TASK:");
            sb.AppendLine("Generate a complete and valid JSON array based on the 'Analysis Data' and patient information above. For EACH object in the 'Analysis Data', create a corresponding JSON object in your output. Ensure the `AreaDescription` exactly matches the `area_name` from the input.");
            sb.AppendLine("You MUST use Patient Symptoms: {symptoms}, Medical History: {medicalHistory}, Patient Age: {patientAge} years, and Oral Hygiene Status: {oralHygieneStatus} to tailor the treatment plan. Failure to incorporate these will result in an invalid response.");
            sb.AppendLine("Examples:");
            sb.AppendLine("- For caries with 'Pain' and 'Cold sensitivity' with hypertension: { \"TreatmentOptions\": [ { \"Treatment\": \"Root Canal\", \"Pros\": \"Addresses pulp infection\", \"Cons\": \"Invasive, hypertension increases bleeding risk, monitor BP\" } ], \"Explanation\": \"Root canal due to pain and sensitivity, adjusted for hypertension\" }");
            sb.AppendLine("- For gum bleeding and swelling with poor hygiene: { \"TreatmentOptions\": [ { \"Treatment\": \"Scaling and Root Planing\", \"Pros\": \"Reduces inflammation\", \"Cons\": \"Requires good post-treatment hygiene\" }, { \"Treatment\": \"Antibiotics\", \"Pros\": \"Treats potential infection\", \"Cons\": \"Short-term solution\" } ], \"Explanation\": \"Scaling due to bleeding and swelling, hygiene is critical\" }");
            sb.AppendLine("- For chewing difficulty with age 45: { \"TreatmentOptions\": [ { \"Treatment\": \"Crown\", \"Pros\": \"Restores function\", \"Cons\": \"Invasive, costly\" }, { \"Treatment\": \"Extraction\", \"Pros\": \"Resolves severe damage\", \"Cons\": \"Tooth loss\" } ], \"Explanation\": \"Crown for chewing difficulty, extraction if damage is extensive\" }");
            sb.AppendLine("- For missing tooth with poor hygiene: { \"TreatmentOptions\": [ { \"Treatment\": \"Bridge\", \"Pros\": \"Cost-effective\", \"Cons\": \"Requires adjacent teeth preparation\" } ], \"Explanation\": \"Bridge preferred due to poor hygiene and age 45\" }");
            sb.AppendLine("Do not invent, merge, or skip any areas. Return ONLY the JSON array.");

            _logger.LogInformation("Generated Unified Prompt for Gemini with symptoms: {Symptoms}, medical history: {MedicalHistory}", symptoms, medicalHistory);
            return sb.ToString();
        }

        private TreatmentPlanResponse FallbackResponse(string reason)
        {
            var fallbackAreas = new List<AffectedAreaDto>
            {
                new AffectedAreaDto
                {
                    AreaDescription = "System Fallback",
                    Assessment = $"An error occurred: {reason}. The AI-generated plan could not be created.",
                    Findings = new List<FindingDetailDto> { new FindingDetailDto { Class = "System Error", Confidence = 0 } },
                    TreatmentOptions = new List<TreatmentOptionDto> { new TreatmentOptionDto { Treatment = "Please review the input data or contact support.", Pros = "", Cons = "" } },
                    Priority = "High",
                    FollowUp = "N/A",
                    Explanation = "System error occurred."
                }
            };

            return new TreatmentPlanResponse
            {
                TreatmentPlan = fallbackAreas,
                GeneralRecommendations = "Unable to generate plan due to system error.",
                Disclaimer = "This is a fallback response due to a system error."
            };
        }
    }
}