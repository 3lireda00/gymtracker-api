using GymTracker.Api.Data;
using GymTracker.Api.DTOs.Auth;
using GymTracker.Api.Models;
using GymTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(AppDbContext db, PasswordService passwords, TokenService tokens, GoogleTokenService google) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email)) return Conflict(new { message = "Email is already registered." });
        var user = new User { Name = dto.Name.Trim(), Email = email, PasswordHash = passwords.Hash(dto.Password) };
        db.Users.Add(user); await db.SaveChangesAsync();
        return Created("", tokens.Create(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == dto.Email.Trim().ToLowerInvariant());
        if (user?.PasswordHash is null || !passwords.Verify(dto.Password, user.PasswordHash)) return Unauthorized(new { message = "Invalid email or password." });
        return Ok(tokens.Create(user));
    }

    [HttpPost("google")]
    public async Task<ActionResult<AuthResponseDto>> Google(GoogleAuthDto dto, CancellationToken cancellationToken)
    {
        var profile = await google.ValidateAsync(dto.IdToken, cancellationToken);
        if (profile is null) return Unauthorized(new { message = "Invalid Google ID token." });
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == profile.Email);
        if (user is null) { user = new User { Email = profile.Email, Name = profile.Name, GoogleSubject = profile.Subject }; db.Users.Add(user); }
        else if (user.GoogleSubject is null) user.GoogleSubject = profile.Subject;
        await db.SaveChangesAsync(); return Ok(tokens.Create(user));
    }
}
