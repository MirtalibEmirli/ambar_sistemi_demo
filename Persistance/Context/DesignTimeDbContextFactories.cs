using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistance.Context;

/// <summary>
/// Shared helper to resolve a connection string for design-time tooling.
/// Migrations are generated without touching the database, so a localdb default
/// is sufficient; an environment variable can override it for "database update".
/// </summary>
internal static class DesignTimeConfig
{
    public static string GetConnectionString(string environmentVariable, string fallback)
        => Environment.GetEnvironmentVariable(environmentVariable) ?? fallback;
}

/// <summary>
/// Enables <c>dotnet ef migrations add ... --context NextWareHouseDevDbContext</c>.
/// </summary>
public class NextWareHouseDevDbContextFactory : IDesignTimeDbContextFactory<NextWareHouseDevDbContext>
{
    public NextWareHouseDevDbContext CreateDbContext(string[] args)
    {
        var connectionString = DesignTimeConfig.GetConnectionString(
            "NEXTWAREHOUSE_DEV_CONNECTION",
                    "Server=.;Database=NextWareHouseDevDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");


        var options = new DbContextOptionsBuilder<NextWareHouseDevDbContext>()
            .UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(NextWareHouseDevDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure();
            })
            .Options;

        return new NextWareHouseDevDbContext(options, new DesignTimeCurrentUserService());
    }
}

/// <summary>
/// Enables <c>dotnet ef migrations add ... --context NextWareHouseProdDbContext</c>.
/// </summary>
public class NextWareHouseProdDbContextFactory : IDesignTimeDbContextFactory<NextWareHouseProdDbContext>
{
    public NextWareHouseProdDbContext CreateDbContext(string[] args)
    {
        var connectionString = DesignTimeConfig.GetConnectionString(
            "NEXTWAREHOUSE_PROD_CONNECTION",
            "Server=.;Database=NextWareHouseProdDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

        var options = new DbContextOptionsBuilder<NextWareHouseProdDbContext>()
            .UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(NextWareHouseProdDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure();
            })
            .Options;

        return new NextWareHouseProdDbContext(options, new DesignTimeCurrentUserService());
    }
}
