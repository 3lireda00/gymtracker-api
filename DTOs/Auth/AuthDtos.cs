using System.ComponentModel.DataAnnotations;

namespace GymTracker.Api.DTOs.Auth;
public sealed class RegisterDto { [Required, MaxLength(100)] public string Name { get; init; } = string.Empty; [Required, EmailAddress] public string Email { get; init; } = string.Empty; [Required, MinLength(8)] public string Password { get; init; } = string.Empty; }
public sealed class LoginDto { [Required, EmailAddress] public string Email { get; init; } = string.Empty; [Required] public string Password { get; init; } = string.Empty; }
public sealed record AuthResponseDto(string Token, DateTime ExpiresAtUtc, string Name, string Email);
public sealed class GoogleAuthDto { [Required] public string IdToken { get; init; } = string.Empty; }
