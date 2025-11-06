// Services/ProblemDetectionService.cs
using System.Text;
using System.Text.Json;
using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class ProblemDetectionService : IProblemDetectionService
{
    private readonly string _endpoint;
    private readonly string _modelId;
    private readonly string _version;
    private readonly string _apiKey;
    private readonly ILogger<ProblemDetectionService> _logger;

    public ProblemDetectionService(IConfiguration config, ILogger<ProblemDetectionService> logger)
    {
        var section = config.GetSection("Ai:Roboflow:Panoramic");
        _endpoint = section["Endpoint"]!;
        _modelId = section["ModelId"]!;
        _version = section["Version"]!;
        _apiKey = section["ApiKey"]!;
        _logger = logger;
    }

    public async Task<List<PredictionDto>> DetectProblemsAsync(Stream imageStream, float confidence, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await imageStream.CopyToAsync(ms, ct);
        var imageBytes = ms.ToArray();

        string payload = "data:image/jpeg;base64," + Convert.ToBase64String(imageBytes);
        using var content = new StringContent(payload, Encoding.UTF8, "application/x-www-form-urlencoded");

        var requestUrl = $"{_endpoint}{_modelId}/{_version}?api_key={_apiKey}&confidence={(int)(confidence * 100)}&overlap=50";

        using var client = new HttpClient();
        var response = await client.PostAsync(requestUrl, content, ct);

        var responseContent = await response.Content.ReadAsStringAsync(ct);
        var result = JsonSerializer.Deserialize<RoboflowResponse>(responseContent);

        return result?.Predictions.Select(p => new PredictionDto
        {
            X = p.X,
            Y = p.Y,
            Width = p.Width,
            Height = p.Height,
            Class = p.ClassName,
            Confidence = p.Confidence
        }).ToList() ?? new List<PredictionDto>();
    }

}
