using System.ComponentModel.DataAnnotations;
namespace GymTracker.Api.DTOs.WorkoutSets;
public sealed class CreateWorkoutSetDto { [Required] public Guid ExerciseId { get; init; } [Range(1, 100)] public int SetNumber { get; init; } [Range(0, 1000)] public int Reps { get; init; } [Range(0, 10000)] public decimal WeightKg { get; init; } [MaxLength(500)] public string? Notes { get; init; } }
public sealed class UpdateWorkoutSetDto { [Range(0, 1000)] public int Reps { get; init; } [Range(0, 10000)] public decimal WeightKg { get; init; } [MaxLength(500)] public string? Notes { get; init; } }
