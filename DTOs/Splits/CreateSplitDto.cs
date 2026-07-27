using System.ComponentModel.DataAnnotations;
namespace GymTracker.Api.DTOs.Splits;
public sealed class CreateSplitDto { [Required, MaxLength(100)] public string Name { get; init; } = string.Empty; public bool IsTemplate { get; init; } }
