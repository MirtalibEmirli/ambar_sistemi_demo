using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Persistance.Context;

/// <summary>
/// Applies migrations and full development seed (auth + sample warehouse data)
/// to the Development database.
/// </summary>
public class DevDbInitializer
{
    private readonly NextWareHouseDevDbContext _context;
    private readonly ILogger<DevDbInitializer> _logger;

    public DevDbInitializer(NextWareHouseDevDbContext context, ILogger<DevDbInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.MigrateAsync(cancellationToken);
        await SeedData.SeedAuthAsync(_context, cancellationToken);
        await SeedData.SeedWarehouseDomainAsync(_context, cancellationToken);
        _logger.LogInformation("Development database initialized.");
    }
}
