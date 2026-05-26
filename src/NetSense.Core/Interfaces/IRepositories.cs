using NetSense.Core.Entities;

namespace NetSense.Core.Interfaces;

public interface INetworkTargetRepository
{
    Task<IEnumerable<NetworkTarget>> GetAllByUserAsync(Guid userId);
    Task<NetworkTarget?> GetByIdAsync(Guid id);
    Task<IEnumerable<NetworkTarget>> GetAllActiveAsync();
    Task<NetworkTarget> AddAsync(NetworkTarget target);
    Task UpdateAsync(NetworkTarget target);
    Task DeleteAsync(Guid id);
}

public interface IMetricRepository
{
    Task<MetricSnapshot> AddAsync(MetricSnapshot snapshot);
    Task<IEnumerable<MetricSnapshot>> GetByTargetAsync(Guid targetId, int limit = 100);
    Task<IEnumerable<MetricSnapshot>> GetRecentByTargetAsync(Guid targetId, TimeSpan window);
}

public interface IAlertRepository
{
    Task<Alert> AddAsync(Alert alert);
    Task<IEnumerable<Alert>> GetActiveAsync(Guid userId);
    Task<IEnumerable<Alert>> GetByTargetAsync(Guid targetId);
    Task AcknowledgeAsync(Guid alertId);
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);
    Task<User> AddAsync(User user);
    Task<bool> ExistsAsync(string email);
}
