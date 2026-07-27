using GymTracker.Api.Data;
using GymTracker.Api.DTOs;
using GymTracker.Api.DTOs.Exercises;
using GymTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController, Route("api/exercises")]
public sealed class ExercisesController(AppDbContext db) : ApiControllerBase
{
    [AllowAnonymous, HttpGet]
    public async Task<PagedResult<Exercise>> List([FromQuery] PaginationQuery query, [FromQuery] string? search)
    {
        var source = db.Exercises.AsNoTracking().Where(x => !x.IsDeleted && (search == null || x.Name.Contains(search) || x.TargetMuscle.Contains(search)));
        var count = await source.CountAsync();
        var items = await source.OrderBy(x => x.Name).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return new(items, query.Page, query.PageSize, count);
    }
    [HttpPost] public async Task<ActionResult<Exercise>> Create(CreateExerciseDto dto) { var item = new Exercise { Name = dto.Name.Trim(), TargetMuscle = dto.TargetMuscle.Trim(), Description = dto.Description.Trim(), MediaUrl = dto.MediaUrl }; db.Exercises.Add(item); await db.SaveChangesAsync(); return CreatedAtAction(nameof(List), new { item.Id }, item); }
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id) { var item = await db.Exercises.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted); if (item is null) return NotFound(); item.IsDeleted = true; await db.SaveChangesAsync(); return NoContent(); }
}
