using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using NetSense.Core.Entities;
using NetSense.Core.Interfaces;
using NetSense.Shared.DTOs;

namespace NetSense.Infrastructure.Jobs;

// Marker hub class — lets Infrastructure broadcast via SignalR without referencing the API's MetricsHub directly
public class MetricsHubMarker : Hub {}

public class MetricCollectorJob(
    INetworkTargetRepository targetRepo,
    IMetricRepository metricRepo,
    IAlertRepository alertRepo,
    IMetricCollector collector,
    IAnomalyDetectionService anomalyDetector,
    IHubContext<MetricsHubMarker> hubContext,
    ILogger<MetricCollectorJob> logger)
{
    public async Task ExecuteAsync()
    {
        var targets = await targetRepo.GetAllActiveAsync();

        foreach (var target in targets)
        {
            try
            {
                // Collect metric
                var snapshot = await collector.CollectAsync(target);

                // Detect anomaly using recent history
                var history = await metricRepo.GetRecentByTargetAsync(target.Id, TimeSpan.FromMinutes(30));
                var latencyHistory = history.Select(m => m.LatencyMs).ToList();

                if (latencyHistory.Count >= 10)
                    snapshot.IsAnomaly = anomalyDetector.IsAnomaly(latencyHistory, snapshot.LatencyMs);

                // Save metric
                await metricRepo.AddAsync(snapshot);

                // Update target status
                target.Status = DetermineStatus(snapshot, latencyHistory);
                await targetRepo.UpdateAsync(target);

                // Fire alert if anomaly or unreachable
                if (snapshot.IsAnomaly || !snapshot.IsReachable)
                    await FireAlertAsync(target, snapshot);

                // Broadcast via SignalR
                await BroadcastMetricAsync(target, snapshot);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error collecting metrics for target {TargetId}: {Host}", target.Id, target.Host);
            }
        }
    }

    private static TargetStatus DetermineStatus(MetricSnapshot snapshot, List<double> history)
    {
        if (!snapshot.IsReachable) return TargetStatus.Offline;
        if (snapshot.IsAnomaly) return TargetStatus.Degraded;
        if (history.Count > 0 && snapshot.LatencyMs > history.Average() * 2) return TargetStatus.Degraded;
        return TargetStatus.Online;
    }

    private async Task FireAlertAsync(NetworkTarget target, MetricSnapshot snapshot)
    {
        var severity = !snapshot.IsReachable ? AlertSeverity.Critical : AlertSeverity.Warning;
        var message = !snapshot.IsReachable
            ? $"Target '{target.Name}' ({target.Host}) is unreachable!"
            : $"Anomaly detected on '{target.Name}': latency spike to {snapshot.LatencyMs:F0}ms";

        var alert = new Alert
        {
            TargetId = target.Id,
            Message = message,
            Severity = severity,
            LatencyAtAlert = snapshot.LatencyMs
        };

        await alertRepo.AddAsync(alert);

        // Broadcast alert via SignalR
        var broadcast = new LiveAlertBroadcast(
            alert.Id, target.Id, target.Name, message, severity, alert.CreatedAt);

        await hubContext.Clients.All.SendAsync("ReceiveAlert", broadcast);
    }

    private async Task BroadcastMetricAsync(NetworkTarget target, MetricSnapshot snapshot)
    {
        var broadcast = new LiveMetricBroadcast(
            target.Id,
            target.Name,
            snapshot.LatencyMs,
            snapshot.IsReachable,
            snapshot.IsAnomaly,
            target.Status,
            snapshot.Timestamp);

        await hubContext.Clients.All.SendAsync("ReceiveMetric", broadcast);
    }
}
