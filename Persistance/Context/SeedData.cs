using Application.Common.Security;
using Domain.Common.Utility;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Context;

/// <summary>
/// Idempotent seed routines shared by the Dev and Prod initializers.
/// Every helper follows the "ensure" pattern so re-running startup is safe.
/// </summary>
public static class SeedData
{
    public static readonly Guid AdminUserId = new("11111111-1111-1111-1111-111111111111");
    public const string AdminEmail = "admin@gmail.com";
    private const string AdminPassword = "Pass123!";

    /// <summary>Roles (Admin, User) + the admin account with the Admin role.</summary>
    public static async Task SeedAuthAsync(BaseDbContext context, CancellationToken cancellationToken = default)
    {
        var adminRole = await EnsureRoleAsync(context, Roles.Admin, cancellationToken);
        await EnsureRoleAsync(context, Roles.User, cancellationToken);

        var admin = await context.Users
            .FirstOrDefaultAsync(u => u.Email == AdminEmail, cancellationToken);

        if (admin is null)
        {
            admin = new User
            {
                Id = AdminUserId,
                Name = "Admin",
                Surname = "NextWareHouse",
                Email = AdminEmail,
                Password = Utilities.HashPassword(AdminPassword),
                IsActive = true,
                IsEmailVerified = true
            };
            await context.Users.AddAsync(admin, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        var hasAdminRole = await context.UserRoles
            .AnyAsync(ur => ur.UserId == admin.Id && ur.RoleId == adminRole.Id, cancellationToken);

        if (!hasAdminRole)
        {
            await context.UserRoles.AddAsync(new UserRole
            {
                UserId = admin.Id,
                RoleId = adminRole.Id,
                IsActive = true
            }, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>Sample warehouse domain data for local development.</summary>
    public static async Task SeedWarehouseDomainAsync(BaseDbContext context, CancellationToken cancellationToken = default)
    {
        var unit = await EnsureUnitAsync(context, "Ədəd", "Piece", "Штука", "ədd", cancellationToken);
        var category = await EnsureCategoryAsync(context, "Ümumi", "General", "Общий", cancellationToken);
        var warehouse = await EnsureWarehouseAsync(context, "Mərkəzi Anbar", "WH-001", "Bakı", cancellationToken);

        var section = await EnsureSectionAsync(context, warehouse.Id, "A Bölməsi", "SEC-A", cancellationToken);
        var rack = await EnsureRackAsync(context, section.Id, "Rəf 1", "RACK-A1", cancellationToken);
        await EnsureShelfAsync(context, rack.Id, "Polka 1", "SHELF-A1-1", cancellationToken);

        var supplier = await EnsureSupplierAsync(context, "Demo Supplier", "1234567890", cancellationToken);

        var product = await EnsureProductAsync(context, "Nümunə Məhsul", "PRD-0001", "8480000000017",
            category.Id, unit.Id, cancellationToken);

        await EnsureStockAsync(context, warehouse.Id, product.Id, 100m, cancellationToken);
        await EnsureInitialMovementAsync(context, warehouse.Id, product.Id, supplier.Id, 100m, cancellationToken);
    }

    // ---- Ensure helpers ---------------------------------------------------

    private static async Task<Role> EnsureRoleAsync(BaseDbContext context, string roleName, CancellationToken ct)
    {
        var role = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName, ct);
        if (role is not null) return role;

        role = new Role { RoleName = roleName, IsActive = true };
        await context.Roles.AddAsync(role, ct);
        await context.SaveChangesAsync(ct);
        return role;
    }

    private static async Task<Unit> EnsureUnitAsync(BaseDbContext context, string az, string en, string ru, string shortName, CancellationToken ct)
    {
        var unit = await context.Units.FirstOrDefaultAsync(u => u.NameAz == az, ct);
        if (unit is not null) return unit;

        unit = new Unit { NameAz = az, NameEn = en, NameRu = ru, ShortName = shortName, IsActive = true };
        await context.Units.AddAsync(unit, ct);
        await context.SaveChangesAsync(ct);
        return unit;
    }

    private static async Task<ProductCategory> EnsureCategoryAsync(BaseDbContext context, string az, string en, string ru, CancellationToken ct)
    {
        var category = await context.ProductCategories.FirstOrDefaultAsync(c => c.NameAz == az, ct);
        if (category is not null) return category;

        category = new ProductCategory { NameAz = az, NameEn = en, NameRu = ru, IsActive = true };
        await context.ProductCategories.AddAsync(category, ct);
        await context.SaveChangesAsync(ct);
        return category;
    }

    private static async Task<Warehouse> EnsureWarehouseAsync(BaseDbContext context, string name, string code, string address, CancellationToken ct)
    {
        var warehouse = await context.Warehouses.FirstOrDefaultAsync(w => w.Code == code, ct);
        if (warehouse is not null) return warehouse;

        warehouse = new Warehouse { Name = name, Code = code, Address = address, IsActive = true };
        await context.Warehouses.AddAsync(warehouse, ct);
        await context.SaveChangesAsync(ct);
        return warehouse;
    }

    private static async Task<WarehouseSection> EnsureSectionAsync(BaseDbContext context, int warehouseId, string name, string code, CancellationToken ct)
    {
        var section = await context.WarehouseSections.FirstOrDefaultAsync(s => s.WarehouseId == warehouseId && s.Code == code, ct);
        if (section is not null) return section;

        section = new WarehouseSection { WarehouseId = warehouseId, Name = name, Code = code, IsActive = true };
        await context.WarehouseSections.AddAsync(section, ct);
        await context.SaveChangesAsync(ct);
        return section;
    }

    private static async Task<Rack> EnsureRackAsync(BaseDbContext context, int sectionId, string name, string code, CancellationToken ct)
    {
        var rack = await context.Racks.FirstOrDefaultAsync(r => r.WarehouseSectionId == sectionId && r.Code == code, ct);
        if (rack is not null) return rack;

        rack = new Rack { WarehouseSectionId = sectionId, Name = name, Code = code, IsActive = true };
        await context.Racks.AddAsync(rack, ct);
        await context.SaveChangesAsync(ct);
        return rack;
    }

    private static async Task<Shelf> EnsureShelfAsync(BaseDbContext context, int rackId, string name, string code, CancellationToken ct)
    {
        var shelf = await context.Shelves.FirstOrDefaultAsync(s => s.RackId == rackId && s.Code == code, ct);
        if (shelf is not null) return shelf;

        shelf = new Shelf { RackId = rackId, Name = name, Code = code, IsActive = true };
        await context.Shelves.AddAsync(shelf, ct);
        await context.SaveChangesAsync(ct);
        return shelf;
    }

    private static async Task<Supplier> EnsureSupplierAsync(BaseDbContext context, string name, string taxNumber, CancellationToken ct)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.TaxNumber == taxNumber, ct);
        if (supplier is not null) return supplier;

        supplier = new Supplier { Name = name, TaxNumber = taxNumber, IsActive = true };
        await context.Suppliers.AddAsync(supplier, ct);
        await context.SaveChangesAsync(ct);
        return supplier;
    }

    private static async Task<Product> EnsureProductAsync(BaseDbContext context, string name, string code, string barcode, int categoryId, int unitId, CancellationToken ct)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Code == code, ct);
        if (product is not null) return product;

        product = new Product
        {
            NameAz = name,
            Code = code,
            Barcode = barcode,
            ProductCategoryId = categoryId,
            UnitId = unitId,
            IsActive = true
        };
        await context.Products.AddAsync(product, ct);
        await context.SaveChangesAsync(ct);
        return product;
    }

    private static async Task EnsureStockAsync(BaseDbContext context, int warehouseId, int productId, decimal quantity, CancellationToken ct)
    {
        var exists = await context.Stocks.AnyAsync(s => s.WarehouseId == warehouseId && s.ProductId == productId, ct);
        if (exists) return;

        await context.Stocks.AddAsync(new Stock
        {
            WarehouseId = warehouseId,
            ProductId = productId,
            Quantity = quantity,
            MinimumQuantity = 10m
        }, ct);
        await context.SaveChangesAsync(ct);
    }

    private static async Task EnsureInitialMovementAsync(BaseDbContext context, int warehouseId, int productId, int supplierId, decimal quantity, CancellationToken ct)
    {
        var exists = await context.StockMovements.AnyAsync(m => m.WarehouseId == warehouseId && m.ProductId == productId, ct);
        if (exists) return;

        await context.StockMovements.AddAsync(new StockMovement
        {
            WarehouseId = warehouseId,
            ProductId = productId,
            SupplierId = supplierId,
            Quantity = quantity,
            MovementType = StockMovementType.In,
            DocumentNo = "INIT-0001",
            Note = "Initial seed stock",
            MovementDate = Utilities.GetDateTimeNowByEnvironment()
        }, ct);
        await context.SaveChangesAsync(ct);
    }
}
