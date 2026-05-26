using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NetSense.Infrastructure.Data;

/// <summary>
/// Design-time factory for EF Core migrations.
/// Allows `dotnet ef migrations add` to work without a running database or Redis.
/// The connection string here is only used at design time — runtime config comes from appsettings.json.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Design-time only: hardcoded local dev connection string
        const string connectionString =
            "Host=localhost;Port=5432;Database=netsense;Username=postgres;Password=netsense123";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
