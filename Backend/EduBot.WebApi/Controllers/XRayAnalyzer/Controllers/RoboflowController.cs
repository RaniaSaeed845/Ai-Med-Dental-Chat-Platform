//using DentalXrayAPI.Interfaces;
//using DentalXrayAPI.Models;
//using DentalXrayAPI.Services;
//using Microsoft.AspNetCore.Mvc;

//namespace DentalXrayAPI.Controllers
//{
//    [ApiController]
//    [Route("api/xray")]
//    public class XrayAnalysisController : ControllerBase
//    {
//        private readonly IProblemDetectionService _problemDetectionService;

//        public XrayAnalysisController(IProblemDetectionService problemDetectionService)
//        {
//            _problemDetectionService = problemDetectionService;
//        }

//        [HttpPost("analyze")]
//        public async Task<IActionResult> Analyze([FromForm] ImageUploadRequest request)
//        {
//            if (request.Image == null || request.Image.Length == 0)
//                return BadRequest("Image is required.");

//            var result = await _problemDetectionService.DetectProblemsAsync(request.Image, request.ConfidenceThreshold);

//            return Ok(result);
//        }
//    }
//}
