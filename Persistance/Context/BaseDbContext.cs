using System.Reflection;
using Application.Common.Interfaces.Services;
using Domain.Common.Entities;
using Domain.Common.Utility;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Context;

/// <summary>
/// Holds every <see cref="DbSet{TEntity}"/> and the cross-cutting behavior shared by
/// the Dev and Prod contexts: automatic audit stamping in <see cref="SaveChangesAsync"/>
/// and a global soft-delete query filter applied to all <see cref="ISoftDelete"/> entities.
/// </summary>
public abstract class BaseDbContext : DbContext
{
    private readonly ICurrentUserService _currentUserService;

    protected BaseDbContext(DbContextOptions options, ICurrentUserService currentUserService)
        : base(options)
        => _currentUserService = currentUserService;

    // ---- Auth -------------------------------------------------------------
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    // ---- Physical hierarchy: Warehouse → Section → Rack → Shelf -----------
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseSection> WarehouseSections => Set<WarehouseSection>();
    public DbSet<Rack> Racks => Set<Rack>();
    public DbSet<Shelf> Shelves => Set<Shelf>();

    // ---- Catalog ----------------------------------------------------------
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    // ---- Inventory --------------------------------------------------------
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        ApplyGlobalSoftDeleteFilter(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditInformation();
        return base.SaveChanges();
    }

    // ---- Audit ------------------------------------------------------------
    private void ApplyAuditInformation()
    {
        var now = Utilities.GetDateTimeNowByEnvironment();
        var userId = _currentUserService.UserGuid;

        foreach (var entry in ChangeTracker.Entries<IAudited>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity is IHasCreationTime creation && creation.CreatedDate == default)
                        creation.CreatedDate = now;
                    if (entry.Entity is ICreationAudited createdBy && createdBy.CreatedUserId is null)
                        createdBy.CreatedUserId = userId;
                    break;

                case EntityState.Modified:
                    if (entry.Entity is IHasModificationTime modification)
                        modification.LastModifiedDate = now;
                    if (entry.Entity is IModificationAudited modifiedBy)
                        modifiedBy.LastModifiedUserId = userId;
                    break;

                case EntityState.Deleted:
                    if (entry.Entity is ISoftDelete softDelete)
                    {
                        // Cancel the physical delete and turn it into a soft delete.
                        entry.State = EntityState.Modified;
                        softDelete.IsDeleted = true;
                        if (entry.Entity is IHasDeletionTime deletion)
                            deletion.DeletedDate = now;
                        if (entry.Entity is IDeletionAudited deletedBy)
                            deletedBy.DeletedUserId = userId;
                    }
                    break;
            }
        }
    }

    // ---- Global soft-delete query filter ----------------------------------
    private static readonly MethodInfo ConfigureFilterMethod =
        typeof(BaseDbContext).GetMethod(nameof(ConfigureSoftDeleteFilter),
            BindingFlags.NonPublic | BindingFlags.Static)!;

    private static void ApplyGlobalSoftDeleteFilter(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                ConfigureFilterMethod
                    .MakeGenericMethod(entityType.ClrType)
                    .Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    private static void ConfigureSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ISoftDelete
        => modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
}
