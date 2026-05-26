namespace NetSense.Core.Entities;

public enum TargetType
{
    Url,
    IpAddress,
    HttpEndpoint,
    Dns
}

public enum TargetStatus
{
    Unknown,
    Online,
    Degraded,
    Offline
}

public class NetworkTarget
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public TargetType Type { get; set; }
    public int? Port { get; set; }
    public string? ExpectedStatusCode { get; set; }
    public bool IsActive { get; set; } = true;
    public TargetStatus Status { get; set; } = TargetStatus.Unknown;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid OwnerId { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<MetricSnapshot> Metrics { get; set; } = [];
    public ICollection<Alert> Alerts { get; set; } = [];
}
