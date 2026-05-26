using NetSense.Core.Entities;

namespace NetSense.Core.Interfaces;

public interface IMetricCollector
{
    Task<MetricSnapshot> CollectAsync(NetworkTarget target);
}

public interface IAnomalyDetectionService
{
    bool IsAnomaly(IEnumerable<double> latencyHistory, double currentLatency);
}

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan expiry);
    Task RemoveAsync(string key);
}
