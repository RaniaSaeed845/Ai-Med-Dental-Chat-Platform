using EduBot.Application.DTOs.XRayAnalyzer.DTOs;

namespace EduBot.Application.Interfaces.XRayAnalyzer.Interfaces
{
    public interface ITreatmentPlanner
    {
        Task<TreatmentPlanResponse> GeneratePlanAsync(List<DiagnosisClusterDto> clusters,
            List<ToothDto> correctedTeeth, string symptoms, string medicalHistory,
            int? patientAge,string oralHygieneStatus,CancellationToken ct);
    }
}