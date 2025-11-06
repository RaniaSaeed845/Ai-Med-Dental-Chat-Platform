using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduBot.Domain.Services.XRayAnalyzer.Services
{
    public class DbscanClusteringService : IDiagnosisClusteringService
    {
        private readonly double _epsilon;
        private readonly int _minPoints;

        // حالة النقاط أثناء التنفيذ
        private enum PointStatus { Unvisited, Visited }

        public DbscanClusteringService()
        {
            _epsilon = 30.0;
            _minPoints = 2;
        }

        public List<DiagnosisClusterDto> ClusterDetections(List<PredictionDto> detections)
        {
            if (detections == null || detections.Count == 0)
                return new List<DiagnosisClusterDto>();

            // -1: غير محدد, 0: ضوضاء, 1...N: رقم المجموعة
            var clusterIds = new int[detections.Count];
            for (int i = 0; i < clusterIds.Length; i++) { clusterIds[i] = -1; }

            int currentClusterId = 1; // سنبدأ المجموعات من 1

            for (int i = 0; i < detections.Count; i++)
            {
                if (clusterIds[i] != -1) // تم زيارتها بالفعل
                    continue;

                var neighbors = GetNeighbors(detections, i, _epsilon);

                if (neighbors.Count < _minPoints)
                {
                    clusterIds[i] = 0; // تمييزها كضوضاء (مؤقتًا)
                    continue;
                }

                // هذه نقطة نواة، ابدأ مجموعة جديدة
                ExpandCluster(detections, i, neighbors, currentClusterId, clusterIds, _epsilon, _minPoints);
                currentClusterId++;
            }

            // تجميع النتائج النهائية
            var groupedResults = new Dictionary<int, DiagnosisClusterDto>();
            for (int i = 0; i < detections.Count; i++)
            {
                int clusterId = clusterIds[i];
                if (clusterId > 0) // فقط المجموعات الحقيقية (أكبر من 0)
                {
                    if (!groupedResults.ContainsKey(clusterId))
                    {
                        groupedResults[clusterId] = new DiagnosisClusterDto { ClusterId = clusterId };
                    }
                    groupedResults[clusterId].Detections.Add(detections[i]);
                }
            }

            return groupedResults.Values.ToList();
        }

        private void ExpandCluster(List<PredictionDto> detections, int pointIndex, List<int> neighbors, int clusterId, int[] clusterIds, double epsilon, int minPoints)
        {
            var queue = new Queue<int>(neighbors);
            clusterIds[pointIndex] = clusterId; // إضافة النقطة الأصلية للمجموعة

            while (queue.Count > 0)
            {
                var currentPointIndex = queue.Dequeue();

                // إذا كانت النقطة ضوضاء، قم بتغييرها لتنتمي لهذه المجموعة
                // إذا لم تتم زيارتها، قم بزيارتها وتوسيع الجيران
                if (clusterIds[currentPointIndex] == 0 || clusterIds[currentPointIndex] == -1)
                {
                    clusterIds[currentPointIndex] = clusterId; // أضفها للمجموعة الحالية

                    // إذا كانت هذه النقطة هي أيضًا نقطة نواة، أضف جيرانها إلى قائمة الانتظار
                    var currentNeighbors = GetNeighbors(detections, currentPointIndex, epsilon);
                    if (currentNeighbors.Count >= minPoints)
                    {
                        foreach (var neighborIndex in currentNeighbors)
                        {
                            // أضف فقط النقاط التي لم يتم تعيينها في مجموعة بعد أو كانت ضوضاء
                            if (clusterIds[neighborIndex] == -1 || clusterIds[neighborIndex] == 0)
                            {
                                queue.Enqueue(neighborIndex);
                            }
                        }
                    }
                }
            }
        }

        // هذه الدالة صحيحة ولا تحتاج لتغيير
        private List<int> GetNeighbors(List<PredictionDto> detections, int pointIndex, double epsilon)
        {
            var neighbors = new List<int>();
            var p1 = detections[pointIndex];
            for (int i = 0; i < detections.Count; i++)
            {
                if (i == pointIndex) continue; // لا تقارن النقطة بنفسها
                var p2 = detections[i];
                var distance = Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
                if (distance <= epsilon)
                {
                    neighbors.Add(i);
                }
            }
            // في DBSCAN، قائمة الجيران يجب أن تشمل النقطة نفسها لتلبية شرط minPoints
            neighbors.Add(pointIndex);
            return neighbors;
        }
    }
}
