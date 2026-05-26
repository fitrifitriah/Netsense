using Microsoft.EntityFrameworkCore;
using NetSense.Core.Entities;
using NetSense.Core.Interfaces;
using NetSense.Infrastructure.Data;

namespace NetSense.Infrastructure.Repositories;

public class NetworkTargetRepository(AppDbContext db) : INetworkTargetRepository
{
    public async Task<IEnumerable<NetworkTarget>> GetAllByUserAsync(Guid userId) =>
        await db.NetworkTargets.Where(t => t.OwnerId == userId).ToListAsync();

    public async Task<NetworkTarget?> GetByIdAsync(Guid id) =>
        await db.NetworkTargets.Include(t => t.Owner).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IEnumerable<NetworkTarget>> GetAllActiveAsync() =>
        await db.NetworkTargets.Where(t => t.IsActive).ToListAsync();

    public async Task<NetworkTarget> AddAsync(NetworkTarget target)
    {
        db.NetworkTargets.Add(target);
        await db.SaveChangesAsync();
        return target;
    }

    public async Task UpdateAsync(NetworkTarget target)
    {
        db.NetworkTargets.Update(target);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var target = await db.NetworkTargets.FindAsync(id);
        if (target is not null)
        {
            db.NetworkTargets.Remove(target);
            await db.SaveChangesAsync();
        }
    }
}

public class MetricRepository(AppDbContext db) : IMetricRepository
{
    public async Task<MetricSnapshot> AddAsync(MetricSnapshot snapshot)
    {
        db.MetricSnapshots.Add(snapshot);
        await db.SaveChangesAsync();
        return snapshot;
    }

    public async Task<IEnumerable<MetricSnapshot>> GetByTargetAsync(Guid targetId, int limit = 100) =>
        await db.MetricSnapshots
            .Where(m => m.TargetId == targetId)
            .OrderByDescending(m => m.Timestamp)
            .Take(limit)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();

    public async Task<IEnumerable<MetricSnapshot>> GetRecentByTargetAsync(Guid targetId, TimeSpan window)
    {
        var cutoff = DateTime.UtcNow - window;
        return await db.MetricSnapshots
            .Where(m => m.TargetId == targetId && m.Timestamp >= cutoff)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();
    }
}

public class AlertRepository(AppDbContext db) : IAlertRepository
{
    public async Task<Alert> AddAsync(Alert alert)
    {
        db.Alerts.Add(alert);
        await db.SaveChangesAsync();
        return alert;
    }

    public async Task<IEnumerable<Alert>> GetActiveAsync(Guid userId) =>
        await db.Alerts
            .Include(a => a.Target)
            .Where(a => a.Target.OwnerId == userId && a.Status == AlertStatus.Active)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Alert>> GetByTargetAsync(Guid targetId) =>
        await db.Alerts
            .Include(a => a.Target)
            .Where(a => a.TargetId == targetId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task AcknowledgeAsync(Guid alertId)
    {
        var alert = await db.Alerts.FindAsync(alertId);
        if (alert is not null)
        {
            alert.Status = AlertStatus.Acknowledged;
            alert.AcknowledgedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
    }
}

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email) =>
        await db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByIdAsync(Guid id) =>
        await db.Users.FindAsync(id);

    public async Task<User> AddAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> ExistsAsync(string email) =>
        await db.Users.AnyAsync(u => u.Email == email);
}
