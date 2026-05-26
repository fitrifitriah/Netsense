using NetSense.Core.Entities;

namespace NetSense.Shared.DTOs;

// Auth DTOs
public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Username, string Email, DateTime ExpiresAt);

// Target DTOs
public record CreateTargetRequest(
    string Name,
    string Host,
    TargetType Type,
    int? Port,
    string? ExpectedStatusCode
);

public record UpdateTargetRequest(
    string Name,
    string Host,
    TargetType Type,
    int? Port,
    string? ExpectedStatusCode,
    bool IsActive
);

public record TargetResponse(
    Guid Id,
    string Name,
    string Host,
    TargetType Type,
    int? Port,
    bool IsActive,
    TargetStatus Status,
    DateTime CreatedAt
);

// Metric DTOs
public record MetricResponse(
    Guid Id,
    Guid TargetId,
    double LatencyMs,
    bool IsReachable,
    int? StatusCode,
    double? PacketLoss,
    string? DnsResolvedIp,
    bool IsAnomaly,
    DateTime Timestamp
);

// Alert DTOs
public record AlertResponse(
    Guid Id,
    Guid TargetId,
    string TargetName,
    string Message,
    AlertSeverity Severity,
    AlertStatus Status,
    double? LatencyAtAlert,
    DateTime CreatedAt
);

// SignalR live broadcast DTO
public record LiveMetricBroadcast(
    Guid TargetId,
    string TargetName,
    double LatencyMs,
    bool IsReachable,
    bool IsAnomaly,
    TargetStatus Status,
    DateTime Timestamp
);

public record LiveAlertBroadcast(
    Guid AlertId,
    Guid TargetId,
    string TargetName,
    string Message,
    AlertSeverity Severity,
    DateTime CreatedAt
);
