using System.ComponentModel.DataAnnotations;
namespace GymTracker.Api.DTOs.SplitDays;
public sealed class CreateSplitDayDto { [Required, MaxLength(100)] public string Name { get; init; } = string.Empty; [Range(1, 100)] public int Order { get; init; } }
public sealed class AddExerciseToSplitDayDto { [Required] public Guid ExerciseId { get; init; } [Range(1, 100)] public int Order { get; init; } [Range(1, 20)] public int? TargetSets { get; init; } [Range(1, 100)] public int? TargetReps { get; init; } }
