using GymTracker.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

public sealed record ProgressDto(decimal? MaxWeightKg, decimal? EstimatedOneRepMaxKg, object? LastPerformance, IReadOnlyCollection<object> History);

[ApiController, Route("api/progress")]
public sealed class ProgressController(AppDbContext db) : ApiControllerBase
{
    [HttpGet("exercises/{exerciseId:guid}")]
    public async Task<ActionResult<ProgressDto>> Exercise(Guid exerciseId)
    {
        var sets = await db.WorkoutSets.Where(x => x.ExerciseId == exerciseId && x.WorkoutSession.UserId == UserId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync();
        if (sets.Count == 0) return Ok(new ProgressDto(null, null, null, []));
        var pr = sets.Max(x => x.WeightKg);
        var orm = sets.Max(x => x.WeightKg * (1 + x.Reps / 30m));
        var last = sets.First();
        var history = sets.OrderBy(x => x.CreatedAtUtc).Select(x => (object)new { x.CreatedAtUtc, x.WeightKg, x.Reps, EstimatedOneRepMaxKg = Math.Round(x.WeightKg * (1 + x.Reps / 30m), 2) }).ToList();
        return Ok(new ProgressDto(pr, Math.Round(orm, 2), new { last.CreatedAtUtc, last.WeightKg, last.Reps, last.Notes }, history));
    }
}
