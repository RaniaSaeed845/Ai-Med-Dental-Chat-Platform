using EduBot.Application.DTOs.XRayAnalyzer.DTOs;

namespace EduBot.Application.Interfaces.XRayAnalyzer.Interfaces
{
    public interface IDiagnosisClusteringService
    {
        List<DiagnosisClusterDto> ClusterDetections(List<PredictionDto> detections);
    }
}
