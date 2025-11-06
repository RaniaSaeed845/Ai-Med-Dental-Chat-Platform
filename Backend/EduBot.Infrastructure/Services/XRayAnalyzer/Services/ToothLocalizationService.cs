// Services/ToothLocalizationService.cs
using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class ToothLocalizationService : IToothLocalizationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ToothLocalizationService> _logger;
    private readonly string _baseUrl;
    private readonly string _modelId;
    private readonly string _version;
    private readonly string _apiKey;

    public ToothLocalizationService(IHttpClientFactory httpClientFactory, IConfiguration config, ILogger<ToothLocalizationService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("RoboflowClient");
        _logger = logger;

        var section = config.GetSection("Ai:Roboflow:ToothLocalization");
        _baseUrl = section["Endpoint"]!;
        _modelId = section["ModelId"]!;
        _version = section["Version"]!;
        _apiKey = section["ApiKey"]!;
    }

    public async Task<List<ToothDto>> DetectTeethAsync(Stream imageStream, float confidence, CancellationToken ct)
    {
        // حول الصورة إلى Base64
        using var ms = new MemoryStream();
        await imageStream.CopyToAsync(ms, ct);
        var imageBytes = ms.ToArray();
        string payload = "data:image/jpeg;base64," + Convert.ToBase64String(imageBytes);

        using var content = new StringContent(payload, Encoding.UTF8, "application/x-www-form-urlencoded");

        var requestUrl = $"{_baseUrl}{_modelId}/{_version}?api_key={_apiKey}&confidence={confidence}&overlap=0.5";
        var response = await _httpClient.PostAsync(requestUrl, content, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("Roboflow API request failed with status {StatusCode}. Response: {ErrorContent}", response.StatusCode, errorContent);
            return new List<ToothDto>();
        }

        var responseBody = await response.Content.ReadAsStringAsync(ct);
        _logger.LogInformation("Raw Roboflow Response: {ResponseBody}", responseBody);

        var roboflowResult = JsonSerializer.Deserialize<RoboflowResponse>(responseBody);

        if (roboflowResult?.Predictions == null)
        {
            _logger.LogWarning("Failed to deserialize Roboflow response or predictions list is null.");
            return new List<ToothDto>();
        }

        var teeth = roboflowResult.Predictions
    .Where(p => p != null && int.TryParse(p.ClassName, out _)) // 1. فلترة أولية للإبقاء على الأرقام فقط
    .Select(p => new ToothDto
    {
        X = p.X,
        Y = p.Y,
        Width = p.Width,
        Height = p.Height,
        Confidence = p.Confidence, // 2. تعيين قيمة الثقة
        ToothId = int.Parse(p.ClassName), // الآن التحويل آمن
        ToothName = p.ClassName
    })
    .ToList();

        _logger.LogInformation("Successfully detected and parsed {ToothCount} teeth after filtering non-numeric classes.", teeth.Count);
        return teeth;
    }
    // يمكنك وضع هذه الدالة داخل كلاس DentalAnalysisController
    public double CalculateIoU(ToothDto boxA, ToothDto boxB)
    {
        // حساب إحداثيات منطقة التقاطع
        double xA = Math.Max(boxA.X, boxB.X);
        double yA = Math.Max(boxA.Y, boxB.Y);
        double xB = Math.Min(boxA.X + boxA.Width, boxB.X + boxB.Width);
        double yB = Math.Min(boxA.Y + boxA.Height, boxB.Y + boxB.Height);

        // حساب مساحة منطقة التقاطع
        double intersectionArea = Math.Max(0, xB - xA) * Math.Max(0, yB - yA);

        // حساب مساحة كل مربع
        double boxAArea = boxA.Width * boxA.Height;
        double boxBArea = boxB.Width * boxB.Height;

        // حساب مساحة الاتحاد
        double unionArea = boxAArea + boxBArea - intersectionArea;

        // حساب IoU
        return unionArea > 0 ? intersectionArea / unionArea : 0;
    }



}
