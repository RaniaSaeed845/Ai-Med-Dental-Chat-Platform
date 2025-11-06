using Microsoft.AspNetCore.Http;
namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class AnalysisRequest
    {
        public IFormFile Image { get; set; }
        public float ConfidenceThreshold { get; set; } = 0.03f;

        public string Symptoms { get; set; } // أعراض المريض (مثل ألم، حساسية، تورم)
        public string MedicalHistory { get; set; } // تاريخ طبي (مثل أمراض مزمنة، تدخين)
        public int PatientAge { get; set; } // العمر (مهم لخيارات العلاج)
        public string OralHygieneStatus { get; set; } // حالة نظافة الفم (good/poor)
    }
}
