using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Diagnostics;
using NetSense.Core.Entities;
using NetSense.Core.Interfaces;

namespace NetSense.Infrastructure.Services;

public class MetricCollectorService : IMetricCollector
{
    private readonly HttpClient _httpClient;

    public MetricCollectorService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("MetricCollector");
    }

    public async Task<MetricSnapshot> CollectAsync(NetworkTarget target)
    {
        return target.Type switch
        {
            TargetType.Url or TargetType.HttpEndpoint => await CollectHttpAsync(target),
            TargetType.IpAddress => await CollectPingAsync(target),
            TargetType.Dns => await CollectDnsAsync(target),
            _ => await CollectPingAsync(target)
        };
    }

    private async Task<MetricSnapshot> CollectHttpAsync(NetworkTarget target)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var url = target.Host.StartsWith("http") ? target.Host : $"https://{target.Host}";
            if (target.Port.HasValue)
                url = $"{url}:{target.Port}";

            var response = await _httpClient.GetAsync(url);
            sw.Stop();

            var expectedCode = string.IsNullOrEmpty(target.ExpectedStatusCode)
                ? null
                : (int?)int.Parse(target.ExpectedStatusCode);

            var isReachable = expectedCode.HasValue
                ? (int)response.StatusCode == expectedCode
                : response.IsSuccessStatusCode;

            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = sw.Elapsed.TotalMilliseconds,
                IsReachable = isReachable,
                StatusCode = (int)response.StatusCode,
                Timestamp = DateTime.UtcNow
            };
        }
        catch
        {
            sw.Stop();
            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = sw.Elapsed.TotalMilliseconds,
                IsReachable = false,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    private async Task<MetricSnapshot> CollectPingAsync(NetworkTarget target)
    {
        using var ping = new Ping();
        var sw = Stopwatch.StartNew();
        try
        {
            var reply = await ping.SendPingAsync(target.Host, 5000);
            sw.Stop();

            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = reply.Status == IPStatus.Success ? reply.RoundtripTime : sw.Elapsed.TotalMilliseconds,
                IsReachable = reply.Status == IPStatus.Success,
                PacketLoss = reply.Status == IPStatus.Success ? 0 : 100,
                Timestamp = DateTime.UtcNow
            };
        }
        catch
        {
            sw.Stop();
            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = sw.Elapsed.TotalMilliseconds,
                IsReachable = false,
                PacketLoss = 100,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    private async Task<MetricSnapshot> CollectDnsAsync(NetworkTarget target)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(target.Host);
            sw.Stop();

            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = sw.Elapsed.TotalMilliseconds,
                IsReachable = addresses.Length > 0,
                DnsResolvedIp = addresses.FirstOrDefault()?.ToString(),
                Timestamp = DateTime.UtcNow
            };
        }
        catch
        {
            sw.Stop();
            return new MetricSnapshot
            {
                TargetId = target.Id,
                LatencyMs = sw.Elapsed.TotalMilliseconds,
                IsReachable = false,
                Timestamp = DateTime.UtcNow
            };
        }
    }
}
