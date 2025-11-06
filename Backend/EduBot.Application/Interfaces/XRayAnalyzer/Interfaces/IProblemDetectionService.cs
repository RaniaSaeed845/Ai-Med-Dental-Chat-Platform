using EduBot.Application.DTOs.XRayAnalyzer.DTOs;

namespace EduBot.Application.Interfaces.XRayAnalyzer.Interfaces
{
    public interface IProblemDetectionService
    {
        Task<List<PredictionDto>> DetectProblemsAsync(Stream imageStream, float confidence, CancellationToken ct);

    }
}
