using Application.Common.Interfaces.Repos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistance.Context;
using Persistance.Repositories;

namespace Persistance;

/// <summary>
/// Registers the persistence layer: both DbContexts, the active <see cref="Context.BaseDbContext"/>
/// (selected by <c>DatabaseSettings:UseDevDbAsDefault</c>), the open-generic repository,
/// and the database initializers.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddPersistance(this IServiceCollection services, IConfiguration configuration)
    {
        var useDevDb = bool.TryParse(configuration["DatabaseSettings:UseDevDbAsDefault"], out var devFlag) && devFlag;

        var devConnection = configuration.GetConnectionString("NextWareHouseDevDb");
        var prodConnection = configuration.GetConnectionString("NextWareHouseProdDb");

        services.AddDbContext<NextWareHouseDevDbContext>(options =>
            options.UseSqlServer(devConnection, sql =>
            {
                sql.MigrationsAssembly(typeof(NextWareHouseDevDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure();
            }));

        services.AddDbContext<NextWareHouseProdDbContext>(options =>
            options.UseSqlServer(prodConnection, sql =>
            {
                sql.MigrationsAssembly(typeof(NextWareHouseProdDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure();
            }));

        // The repository depends on the abstract BaseDbContext; resolve it to the
        // environment-appropriate concrete context.
        services.AddScoped<BaseDbContext>(sp => useDevDb
            ? sp.GetRequiredService<NextWareHouseDevDbContext>()
            : sp.GetRequiredService<NextWareHouseProdDbContext>());

        services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));

        services.AddScoped<DevDbInitializer>();
        services.AddScoped<ProdDbContextInitializer>();

        return services;
    }
}
