namespace NetSense.Core.Entities;

public enum AlertSeverity { Info, Warning, Critical }
public enum AlertStatus { Active, Acknowledged, Resolved }

public class Alert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TargetId { get; set; }
    public string Message { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; }
    public AlertStatus Status { get; set; } = AlertStatus.Active;
    public double? LatencyAtAlert { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcknowledgedAt { get; set; }

    public NetworkTarget Target { get; set; } = null!;
}
