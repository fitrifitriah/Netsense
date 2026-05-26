using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetSense.Core.Entities;
using NetSense.Core.Interfaces;
using NetSense.Shared.DTOs;

namespace NetSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TargetsController(INetworkTargetRepository repo) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TargetResponse>>> GetAll()
    {
        var targets = await repo.GetAllByUserAsync(UserId);
        return Ok(targets.Select(MapToResponse));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TargetResponse>> GetById(Guid id)
    {
        var target = await repo.GetByIdAsync(id);
        if (target is null || target.OwnerId != UserId) return NotFound();
        return Ok(MapToResponse(target));
    }

    [HttpPost]
    public async Task<ActionResult<TargetResponse>> Create([FromBody] CreateTargetRequest request)
    {
        var target = new NetworkTarget
        {
            Name = request.Name,
            Host = request.Host,
            Type = request.Type,
            Port = request.Port,
            ExpectedStatusCode = request.ExpectedStatusCode,
            OwnerId = UserId
        };

        var created = await repo.AddAsync(target);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(created));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTargetRequest request)
    {
        var target = await repo.GetByIdAsync(id);
        if (target is null || target.OwnerId != UserId) return NotFound();

        target.Name = request.Name;
        target.Host = request.Host;
        target.Type = request.Type;
        target.Port = request.Port;
        target.ExpectedStatusCode = request.ExpectedStatusCode;
        target.IsActive = request.IsActive;

        await repo.UpdateAsync(target);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var target = await repo.GetByIdAsync(id);
        if (target is null || target.OwnerId != UserId) return NotFound();

        await repo.DeleteAsync(id);
        return NoContent();
    }

    private static TargetResponse MapToResponse(NetworkTarget t) => new(
        t.Id, t.Name, t.Host, t.Type, t.Port, t.IsActive, t.Status, t.CreatedAt);
}
