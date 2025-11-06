using EduBot.Application.DTOs.Doctor;
using EduBot.Application.DTOs.Login;
using EduBot.Application.DTOs.Student;
using EduBot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduBot.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly IAuthService _authService;
    private readonly IDoctorService _doctorService;

    public AuthController(IStudentService studentService, IAuthService authService, IDoctorService doctorService)
    {
        _studentService = studentService;
        _authService = authService;
        _doctorService = doctorService;
    }

    [HttpPost("register-student")]
    public async Task<IActionResult> RegisterStudent([FromBody] StudentRegistrationDto model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new StudentRegistrationResponseDto
            {
                Success = false,
                Message = "Validation failed",
                Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await _studentService.RegisterStudentAsync(model);

        if (result.Success)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpPost("register-doctor")]
    public async Task<IActionResult> RegisterDoctor([FromBody] DoctorRegistrationDto model)
    {
        var result = await _doctorService.RegisterDoctorAsync(model);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new LoginResponseDto
            {
                Success = false,
                Message = "Validation failed",
                Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await _authService.LoginAsync(model);

        if (result.Success)
            return Ok(result);

        return BadRequest(result);
    }
}
