using System.ComponentModel.DataAnnotations;
namespace GymTracker.Api.DTOs.BodyWeight;
public sealed class CreateBodyWeightDto { [Range(20, 500)] public decimal WeightKg { get; init; } public DateTime? RecordedAtUtc { get; init; } }
