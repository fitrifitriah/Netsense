using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetSense.Core.Interfaces;
using NetSense.Infrastructure.Data;
using NetSense.Infrastructure.Jobs;
using NetSense.Infrastructure.Repositories;
using NetSense.Infrastructure.Services;
using StackExchange.Redis;

namespace NetSense.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // PostgreSQL + EF Core
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // Redis
        var redisConn = config.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConn));
        services.AddScoped<ICacheService, RedisCacheService>();

        // Hangfire is fully registered in the API layer (Program.cs)
        // to avoid referencing Hangfire.AspNetCore from Infrastructure.

        // HttpClient for metric collection
        services.AddHttpClient("MetricCollector", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        // Repositories
        services.AddScoped<INetworkTargetRepository, NetworkTargetRepository>();
        services.AddScoped<IMetricRepository, MetricRepository>();
        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Services
        services.AddScoped<IMetricCollector, MetricCollectorService>();
        services.AddSingleton<IAnomalyDetectionService, AnomalyDetectionService>();

        // Jobs
        services.AddScoped<MetricCollectorJob>();
        // Register the marker hub context so MetricCollectorJob can broadcast via SignalR
        // Note: The actual hub mapping is done in Program.cs using MetricsHub (API layer),
        // but we inject MetricsHubMarker context here to keep Infrastructure decoupled.


        return services;
    }
}
