using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace EduBot.Domain.Services.XRayAnalyzer.Services
{
    public class ToothBasedClusteringService : IDiagnosisClusteringService
    {
        public List<DiagnosisClusterDto> ClusterDetections(List<PredictionDto> detections)
        {
            if (detections == null || !detections.Any())
                return new List<DiagnosisClusterDto>();

            var finalClusters = new List<DiagnosisClusterDto>();

            // --- الخطوة 1: تجميع المشاكل المرتبطة بأسنان ---
            // نقوم بتصفية الاكتشافات التي لها ToothId وتجميعها كالمعتاد
            var toothAssociatedClusters = detections
                .Where(d => d.ToothId.HasValue) // فقط الاكتشافات المرتبطة بسن
                .GroupBy(d => d.ToothId.Value) // الآن يمكننا استخدام .Value لأننا ضمنا أنها ليست null
                .Select(group => new DiagnosisClusterDto
                {
                    ClusterId = group.Key,
                    Detections = group.ToList()
                });

            finalClusters.AddRange(toothAssociatedClusters);

            // --- الخطوة 2: التعامل مع المشاكل غير المرتبطة ---
            // نقوم بتصفية الاكتشافات التي ليس لها ToothId
            var unassociatedDetections = detections.Where(d => !d.ToothId.HasValue);

            // نعامل كل اكتشاف غير مرتبط كمجموعة مستقلة
            // نستخدم عدادًا فريدًا لتجنب تداخل الـ ClusterId مع أرقام الأسنان
            int unassociatedClusterIdCounter = -1; // نبدأ من -1 لتكون الأرقام سالبة ومميزة
            foreach (var detection in unassociatedDetections)
            {
                finalClusters.Add(new DiagnosisClusterDto
                {
                    // نعطيها ID فريد وسالب لتمييزها
                    ClusterId = unassociatedClusterIdCounter--,
                    Detections = new List<PredictionDto> { detection }
                });
            }

            return finalClusters;
        }
    }
}
