using GymTracker.Api.Data;
using GymTracker.Api.DTOs;
using GymTracker.Api.DTOs.SplitDays;
using GymTracker.Api.DTOs.Splits;
using GymTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController, Route("api/splits")]
public sealed class SplitsController(AppDbContext db) : ApiControllerBase
{
    [HttpGet]
    public async Task<PagedResult<UserSplit>> List([FromQuery] PaginationQuery query)
    {
        var source = db.UserSplits.Where(x => x.UserId == UserId && !x.IsDeleted).Include(x => x.Days).ThenInclude(x => x.Exercises);
        var count = await source.CountAsync(); var items = await source.OrderBy(x => x.CreatedAtUtc).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return new(items, query.Page, query.PageSize, count);
    }
    [HttpPost] public async Task<ActionResult<UserSplit>> Create(CreateSplitDto dto) { var split = new UserSplit { UserId = UserId, Name = dto.Name.Trim(), IsTemplate = dto.IsTemplate }; db.UserSplits.Add(split); await db.SaveChangesAsync(); return CreatedAtAction(nameof(List), new { split.Id }, split); }
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id) { var split = await db.UserSplits.SingleOrDefaultAsync(x => x.Id == id && x.UserId == UserId && !x.IsDeleted); if (split is null) return NotFound(); split.IsDeleted = true; await db.SaveChangesAsync(); return NoContent(); }
    [HttpPost("{splitId:guid}/days")]
    public async Task<ActionResult<SplitDay>> AddDay(Guid splitId, CreateSplitDayDto dto)
    {
        if (!await db.UserSplits.AnyAsync(x => x.Id == splitId && x.UserId == UserId && !x.IsDeleted)) return NotFound();
        var day = new SplitDay { UserSplitId = splitId, Name = dto.Name.Trim(), Order = dto.Order }; db.SplitDays.Add(day); await db.SaveChangesAsync(); return Ok(day);
    }
    [HttpPost("days/{dayId:guid}/exercises")]
    public async Task<ActionResult<SplitDayExercise>> AddExercise(Guid dayId, AddExerciseToSplitDayDto dto)
    {
        var owns = await db.SplitDays.AnyAsync(x => x.Id == dayId && x.UserSplit.UserId == UserId && !x.UserSplit.IsDeleted);
        if (!owns || !await db.Exercises.AnyAsync(x => x.Id == dto.ExerciseId && !x.IsDeleted)) return NotFound();
        var item = new SplitDayExercise { SplitDayId = dayId, ExerciseId = dto.ExerciseId, Order = dto.Order, TargetSets = dto.TargetSets, TargetReps = dto.TargetReps };
        db.SplitDayExercises.Add(item); await db.SaveChangesAsync(); return Ok(item);
    }
}
