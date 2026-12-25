using Microsoft.AspNetCore.Mvc;
using TeknikServis.Business.Abstract;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        
        try
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknow";
            var result = await _authService.RegisterAsync(registerDto, ipAddress);
            return Created(string.Empty, new { message = "Kayıt başarılı.", data = result });
        }
        catch (InvalidOperationException ex )
        {
            return BadRequest(new { message = ex.Message});
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {

        try
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknow";
            string token = await _authService.LoginAsync(loginDto, ipAddress);
            return Ok(new { message = "Giriş başarılı.", token});
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message});
        }
    }
}
