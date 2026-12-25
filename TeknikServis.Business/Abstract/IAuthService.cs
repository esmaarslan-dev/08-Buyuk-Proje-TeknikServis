using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Abstract;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress);
    Task<string> LoginAsync(LoginDto loginDto, string ipAddress);
}