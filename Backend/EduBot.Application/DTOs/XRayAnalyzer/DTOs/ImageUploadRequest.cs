using Microsoft.AspNetCore.Http;

namespace EduBot.Application.DTOs.XRayAnalyzer.DTOs
{
    public class ImageUploadRequest
    {
        public IFormFile Image { get; set; }
        public float ConfidenceThreshold { get; set; } = 0.03f;
    }
}
