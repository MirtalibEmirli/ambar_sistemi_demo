using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Persistance.Context;

/// <summary>
/// Applies migrations and minimal seed (auth only: roles + admin) to the
/// Production database.
/// </summary>
public class ProdDbContextInitializer
{
    private readonly NextWareHouseProdDbContext _context;
    private readonly ILogger<ProdDbContextInitializer> _logger;

    public ProdDbContextInitializer(NextWareHouseProdDbContext context, ILogger<ProdDbContextInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.MigrateAsync(cancellationToken);
        await SeedData.SeedAuthAsync(_context, cancellationToken);
        _logger.LogInformation("Production database initialized.");
    }
}
