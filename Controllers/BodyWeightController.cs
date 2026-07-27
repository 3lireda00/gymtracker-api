using GymTracker.Api.Data;
using GymTracker.Api.DTOs;
using GymTracker.Api.DTOs.BodyWeight;
using GymTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController, Route("api/body-weights")]
public sealed class BodyWeightController(AppDbContext db) : ApiControllerBase
{
    [HttpGet] public async Task<PagedResult<BodyWeight>> List([FromQuery] PaginationQuery query) { var source = db.BodyWeights.Where(x => x.UserId == UserId); var count = await source.CountAsync(); var items = await source.OrderByDescending(x => x.RecordedAtUtc).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(); return new(items, query.Page, query.PageSize, count); }
    [HttpPost] public async Task<ActionResult<BodyWeight>> Create(CreateBodyWeightDto dto) { var item = new BodyWeight { UserId = UserId, WeightKg = dto.WeightKg, RecordedAtUtc = dto.RecordedAtUtc ?? DateTime.UtcNow }; db.BodyWeights.Add(item); await db.SaveChangesAsync(); return Ok(item); }
}
