using EduBot.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace EduBot.Infrastructure.Services;

public class GeminiGptClient : IGptClient
{
    private readonly HttpClient _httpClient;
    private const string GeminiModel = "gemini-2.5-flash-lite";
    private const string GeminiUrl = "https://generativelanguage.googleapis.com/v1beta/models/";
    private readonly string _apiKey; 

    public GeminiGptClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;

        _apiKey = config["GeminiAnsweringModel:ApiKey"];
        if (string.IsNullOrEmpty(_apiKey))
            throw new InvalidOperationException("Gemini API Key not found in configuration");

        
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<string> AskAsync(List<PromptMessage> messages)
    {
        
        var requestUrl = $"{GeminiUrl}{GeminiModel}:generateContent";

        var requestPayload = new
        {
            contents = messages.Select(m => new
            {
                role = m.Role.ToLower() == "user" ? "user" : "model",
                parts = new[] { new { text = m.Content } }
            }),
            generationConfig = new
            {
                temperature = 0.7,
            }
        };

        
        var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);

        
        request.Headers.Add("x-goog-api-key", _apiKey);

        var jsonPayload = JsonSerializer.Serialize(requestPayload);
        request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        
        var response = await _httpClient.SendAsync(request);

        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Request to Gemini API failed with status code {response.StatusCode}. Response: {errorContent}");
        }

        
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<GeminiChatResponse>();
        return json?.candidates?.FirstOrDefault()?.content?.parts?.FirstOrDefault()?.text ?? "[no answer]";
    }

    
    public class GeminiChatResponse
    {
        public List<Candidate>? candidates { get; set; }
    }

    public class Candidate
    {
        public Content? content { get; set; }
    }

    public class Content
    {
        public List<Part>? parts { get; set; }
        public string? role { get; set; }
    }

    public class Part
    {
        public string? text { get; set; }
    }
}
