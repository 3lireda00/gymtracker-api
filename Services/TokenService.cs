using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymTracker.Api.DTOs.Auth;
using GymTracker.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace GymTracker.Api.Services;

public sealed class TokenService(IConfiguration configuration)
{
    public AuthResponseDto Create(User user)
    {
        var jwt = configuration.GetSection("Jwt");
        var expires = DateTime.UtcNow.AddMinutes(jwt.GetValue<int?>("ExpirationMinutes") ?? 120);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"] ?? throw new InvalidOperationException("JWT key is missing.")));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new Claim(JwtRegisteredClaimNames.Email, user.Email), new Claim(ClaimTypes.Name, user.Name) };
        var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: expires, signingCredentials: credentials);
        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Name, user.Email);
    }
}
