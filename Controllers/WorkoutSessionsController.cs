using GymTracker.Api.Data;
using GymTracker.Api.DTOs;
using GymTracker.Api.DTOs.WorkoutSets;
using GymTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

public sealed class StartWorkoutDto { public Guid? SplitDayId { get; init; } public string? Name { get; init; } }

[ApiController, Route("api/workout-sessions")]
public sealed class WorkoutSessionsController(AppDbContext db) : ApiControllerBase
{
    [HttpGet]
    public async Task<PagedResult<WorkoutSession>> List([FromQuery] PaginationQuery query)
    {
        var source = db.WorkoutSessions.Where(x => x.UserId == UserId).Include(x => x.Sets).ThenInclude(x => x.Exercise);
        var count = await source.CountAsync(); var items = await source.OrderByDescending(x => x.StartedAtUtc).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return new(items, query.Page, query.PageSize, count);
    }
    [HttpPost("start")]
    public async Task<ActionResult<WorkoutSession>> Start(StartWorkoutDto dto)
    {
        if (dto.SplitDayId is Guid day && !await db.SplitDays.AnyAsync(x => x.Id == day && x.UserSplit.UserId == UserId && !x.UserSplit.IsDeleted)) return NotFound();
        var session = new WorkoutSession { UserId = UserId, SplitDayId = dto.SplitDayId, Name = dto.Name?.Trim() ?? "Workout" }; db.WorkoutSessions.Add(session); await db.SaveChangesAsync(); return Ok(session);
    }
    [HttpPost("{id:guid}/complete")] public async Task<IActionResult> Complete(Guid id) { var item = await db.WorkoutSessions.SingleOrDefaultAsync(x => x.Id == id && x.UserId == UserId); if (item is null) return NotFound(); item.CompletedAtUtc = DateTime.UtcNow; await db.SaveChangesAsync(); return NoContent(); }
    [HttpPost("{id:guid}/sets")]
    public async Task<ActionResult<WorkoutSet>> AddSet(Guid id, CreateWorkoutSetDto dto)
    {
        if (!await db.WorkoutSessions.AnyAsync(x => x.Id == id && x.UserId == UserId) || !await db.Exercises.AnyAsync(x => x.Id == dto.ExerciseId && !x.IsDeleted)) return NotFound();
        var set = new WorkoutSet { WorkoutSessionId = id, ExerciseId = dto.ExerciseId, SetNumber = dto.SetNumber, Reps = dto.Reps, WeightKg = dto.WeightKg, Notes = dto.Notes };
        db.WorkoutSets.Add(set); await db.SaveChangesAsync(); return Ok(set);
    }
    [HttpPut("sets/{setId:guid}")]
    public async Task<ActionResult<WorkoutSet>> UpdateSet(Guid setId, UpdateWorkoutSetDto dto)
    {
        var set = await db.WorkoutSets.Include(x => x.WorkoutSession).SingleOrDefaultAsync(x => x.Id == setId && x.WorkoutSession.UserId == UserId); if (set is null) return NotFound();
        set.Reps = dto.Reps; set.WeightKg = dto.WeightKg; set.Notes = dto.Notes; await db.SaveChangesAsync(); return Ok(set);
    }
}
