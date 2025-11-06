using EduBot.Application.DTOs.XRayAnalyzer.DTOs;

namespace EduBot.Application.Interfaces.XRayAnalyzer.Interfaces
{
    public interface IToothLocalizationService
    {
        Task<List<ToothDto>> DetectTeethAsync(Stream imageStream, float confidence, CancellationToken ct);
    }
}
