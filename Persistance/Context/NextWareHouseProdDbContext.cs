using Application.Common.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Context;

/// <summary>
/// Production database context. Migrations live in
/// <c>Persistance/Migrations/NextWareHouseProdDb</c>.
/// </summary>
public class NextWareHouseProdDbContext : BaseDbContext
{
    public NextWareHouseProdDbContext(
        DbContextOptions<NextWareHouseProdDbContext> options,
        ICurrentUserService currentUserService)
        : base(options, currentUserService)
    {
    }
}
