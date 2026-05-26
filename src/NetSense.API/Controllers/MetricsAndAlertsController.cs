using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetSense.Core.Interfaces;
using NetSense.Shared.DTOs;

namespace NetSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MetricsController(IMetricRepository metricRepo, INetworkTargetRepository targetRepo) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("target/{targetId:guid}")]
    public async Task<ActionResult<IEnumerable<MetricResponse>>> GetByTarget(Guid targetId, [FromQuery] int limit = 100)
    {
        var target = await targetRepo.GetByIdAsync(targetId);
        if (target is null || target.OwnerId != UserId) return NotFound();

        var metrics = await metricRepo.GetByTargetAsync(targetId, limit);
        return Ok(metrics.Select(m => new MetricResponse(
            m.Id, m.TargetId, m.LatencyMs, m.IsReachable,
            m.StatusCode, m.PacketLoss, m.DnsResolvedIp,
            m.IsAnomaly, m.Timestamp)));
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlertsController(IAlertRepository alertRepo, INetworkTargetRepository targetRepo) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlertResponse>>> GetActive()
    {
        var alerts = await alertRepo.GetActiveAsync(UserId);
        return Ok(alerts.Select(MapToResponse));
    }

    [HttpGet("target/{targetId:guid}")]
    public async Task<ActionResult<IEnumerable<AlertResponse>>> GetByTarget(Guid targetId)
    {
        var target = await targetRepo.GetByIdAsync(targetId);
        if (target is null || target.OwnerId != UserId) return NotFound();

        var alerts = await alertRepo.GetByTargetAsync(targetId);
        return Ok(alerts.Select(MapToResponse));
    }

    [HttpPost("{id:guid}/acknowledge")]
    public async Task<IActionResult> Acknowledge(Guid id)
    {
        await alertRepo.AcknowledgeAsync(id);
        return NoContent();
    }

    private static AlertResponse MapToResponse(Core.Entities.Alert a) => new(
        a.Id, a.TargetId, a.Target?.Name ?? "Unknown",
        a.Message, a.Severity, a.Status,
        a.LatencyAtAlert, a.CreatedAt);
}
