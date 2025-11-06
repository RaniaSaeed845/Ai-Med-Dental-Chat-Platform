using EduBot.Application.DTOs.XRayAnalyzer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduBot.Domain.Services.XRayAnalyzer.Services
{
    public class ToothAssociationService
    {
        // --- معايير الترجيح ---
        // كلما زاد التداخل، زادت أهميته بشكل كبير
        private const double IOU_WEIGHT = 100.0;
        // نعطي أهمية للمسافة الأفقية القريبة
        private const double HORIZONTAL_DISTANCE_WEIGHT = 1.5;
        // نعطي أهمية أقل للمسافة الرأسية
        private const double VERTICAL_DISTANCE_WEIGHT = 0.5;
        // حد أقصى للمسافة، أي سن أبعد من هذا الحد يتم تجاهله
        private const double MAX_DISTANCE_THRESHOLD = 75.0;

        public void AssociateDetectionsToTeeth(List<PredictionDto> problemDetections, List<ToothDto> toothDetections)
        {
            if (toothDetections == null || !toothDetections.Any() || problemDetections == null || !problemDetections.Any())
            {
                return;
            }

            foreach (var problem in problemDetections)
            {
                // الخطوة 1: إيجاد أفضل سن مرشح لهذه المشكلة
                var bestCandidate = toothDetections
                    .Select(tooth => new
                    {
                        Tooth = tooth,
                        // حساب "نقاط" لكل احتمال ربط بين المشكلة والسن
                        Score = CalculateAssociationScore(problem, tooth)
                    })
                    // تجاهل أي مرشح نقاطه صفر (بعيد جدًا)
                    .Where(c => c.Score > 0)
                    // ترتيب المرشحين من الأعلى نقاطًا إلى الأقل
                    .OrderByDescending(c => c.Score)
                    // اختيار أفضل مرشح
                    .FirstOrDefault();

                // الخطوة 2: إذا وجدنا مرشحًا جيدًا، قم بالربط
                if (bestCandidate != null)
                {
                    problem.ToothId = bestCandidate.Tooth.ToothId;
                }
                // إذا لم يتم العثور على مرشح مناسب، سيبقى ToothId فارغًا (null)
            }
        }

        /// <summary>
        /// يحسب نقاط الجاذبية بين مشكلة وسن. كلما زادت النقاط، كان الارتباط أفضل.
        /// </summary>
        private double CalculateAssociationScore(PredictionDto problem, ToothDto tooth)
        {
            var iou = CalculateIoU(problem, tooth);

            // إذا كان هناك أي تداخل، فهذا هو العامل الأقوى.
            if (iou > 0)
            {
                // نقاط عالية جدًا بناءً على التداخل
                return iou * IOU_WEIGHT;
            }

            var distance = CalculateCenterDistance(problem, tooth);

            // إذا كان السن بعيدًا جدًا، تجاهله تمامًا
            if (distance.Total > MAX_DISTANCE_THRESHOLD)
            {
                return 0;
            }

            // --- هنا المنطق الجديد للتعامل مع المسافات ---
            // الفكرة: نعاقب المسافة الرأسية ونكافئ المسافة الأفقية القريبة.

            // النقاط الأساسية تأتي من عكس المسافة (كلما قلت المسافة زادت النقاط)
            double baseScore = MAX_DISTANCE_THRESHOLD - distance.Total;

            // حساب عامل الترجيح بناءً على نسبة المسافة الأفقية إلى الرأسية
            // إذا كانت المسافة الأفقية صغيرة جدًا (محاذاة رأسية)، يكون هذا العامل كبيرًا
            // إذا كانت المسافة الرأسية صغيرة جدًا (محاذاة أفقية)، يكون هذا العامل صغيرًا
            // نضيف 1 لتجنب القسمة على صفر
            double horizontalBias = (1 + distance.Vertical) / (1 + distance.Horizontal);

            // نطبق الترجيح على النقاط الأساسية
            // هذا سيعطي أفضلية كبيرة للأسنان التي تقع مباشرة فوق أو تحت المشكلة
            double finalScore = baseScore * horizontalBias;

            return finalScore;
        }

        // دالة حساب IoU تبقى كما هي
        private double CalculateIoU(PredictionDto boxA, ToothDto boxB)
        {
            double xA = Math.Max(boxA.X - (boxA.Width ?? 0) / 2, boxB.X - boxB.Width / 2);
            double yA = Math.Max(boxA.Y - (boxA.Height ?? 0) / 2, boxB.Y - boxB.Height / 2);
            double xB = Math.Min(boxA.X + (boxA.Width ?? 0) / 2, boxB.X + boxB.Width / 2);
            double yB = Math.Min(boxA.Y + (boxA.Height ?? 0) / 2, boxB.Y + boxB.Height / 2);
            double intersectionArea = Math.Max(0, xB - xA) * Math.Max(0, yB - yA);
            double boxAArea = (boxA.Width ?? 0) * (boxA.Height ?? 0);
            double boxBArea = boxB.Width * boxB.Height;
            double unionArea = boxAArea + boxBArea - intersectionArea;
            return unionArea > 0 ? intersectionArea / unionArea : 0;
        }

        // دالة حساب المسافة تم تعديلها لترجع تفاصيل أكثر
        private (double Total, double Horizontal, double Vertical) CalculateCenterDistance(PredictionDto boxA, ToothDto boxB)
        {
            double dx = boxA.X - boxB.X;
            double dy = boxA.Y - boxB.Y;
            return (
                Total: Math.Sqrt(dx * dx + dy * dy),
                Horizontal: Math.Abs(dx),
                Vertical: Math.Abs(dy)
            );
        }
    }
}
