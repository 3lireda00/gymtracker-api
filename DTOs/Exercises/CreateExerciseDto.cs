using System.ComponentModel.DataAnnotations;
namespace GymTracker.Api.DTOs.Exercises;
public sealed class CreateExerciseDto { [Required, MaxLength(120)] public string Name { get; init; } = string.Empty; [Required, MaxLength(80)] public string TargetMuscle { get; init; } = string.Empty; [MaxLength(1000)] public string Description { get; init; } = string.Empty; [Url] public string? MediaUrl { get; init; } }
