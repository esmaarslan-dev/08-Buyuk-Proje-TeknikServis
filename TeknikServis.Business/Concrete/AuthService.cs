using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore; 
using TeknikServis.Business.Abstract;
using TeknikServis.DataAccess;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;
using System.Net.Http.Headers;
using System.Drawing;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace TeknikServis.Business.Concrete;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress)
    {
        bool emailExists = await _context.Users.AnyAsync(u => u.Email ==  registerDto.Email);
        if (emailExists)
        throw new InvalidOperationException("Bu e-posta adresi zaten sistemde kayıtlı. ");

        var user = new User
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = "Customer",
            IsPrivacyPolicyAccepted = registerDto.IsPrivacyPolicyAccepted,
            IsTermsAccepted = registerDto.IsTermsAccepted
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        await _context.AuditLogs.AddAsync(new AuditLog
        {
            UserId = user.Id,
            Action = "UserRegistered",
            EntityName = "User",
            Details = $"{user.Email} adresli kullanıcı kayıt oldu.",
            IpAddress = ipAddress
        });
        await _context.SaveChangesAsync();

        return new UserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<string> LoginAsync(LoginDto loginDto, string ipAddress)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email && u.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {

            await _context.AuditLogs.AddAsync(new AuditLog
            {
                UserId = user?.Id,
                Action = "LoginFailed",
                EntityName = "User",
                Details = "${loginDto.Email} için hatalı giriş denemesi.",
                IpAddress = ipAddress
            });
            await _context.SaveChangesAsync();
            throw new UnauthorizedAccessException("E-posta adresi veya şifre hatalı. ");
    
        }

      var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: creds
    );

    await _context.AuditLogs.AddAsync(new AuditLog
    {
        UserId = user.Id,
        Action = "LoginSuccess",
        EntityName = "User",
        Details = $"{user.Email} sisteme giriş yaptı.",
        IpAddress = ipAddress
    });
    await _context.SaveChangesAsync();

    return new JwtSecurityTokenHandler().WriteToken(token);
    }
}