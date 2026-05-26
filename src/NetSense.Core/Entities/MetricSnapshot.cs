namespace NetSense.Core.Entities;

public class MetricSnapshot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TargetId { get; set; }
    public double LatencyMs { get; set; }
    public bool IsReachable { get; set; }
    public int? StatusCode { get; set; }
    public double? PacketLoss { get; set; }
    public string? DnsResolvedIp { get; set; }
    public bool IsAnomaly { get; set; } = false;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public NetworkTarget Target { get; set; } = null!;
}
