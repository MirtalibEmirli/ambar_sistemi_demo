using Application.Common.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Context;

/// <summary>
/// Development database context. Migrations live in <c>Persistance/Migrations</c>.
/// </summary>
public class NextWareHouseDevDbContext : BaseDbContext
{
    public NextWareHouseDevDbContext(
        DbContextOptions<NextWareHouseDevDbContext> options,
        ICurrentUserService currentUserService)
        : base(options, currentUserService)
    {
    }
}
