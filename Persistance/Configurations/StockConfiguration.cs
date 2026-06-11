using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistance.Configurations.BaseConfiguration;

namespace Persistance.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.WarehouseId).IsRequired();
        builder.Property(x => x.ProductId).IsRequired();
        builder.Property(x => x.Quantity).IsRequired().HasPrecision(18, 2);
        builder.Property(x => x.MinimumQuantity).HasPrecision(18, 2);
        builder.Property(x => x.MaximumQuantity).HasPrecision(18, 2);

        builder.HasOne(x => x.Warehouse)
            .WithMany(w => w.Stocks)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(p => p.Stocks)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // One stock row per product per warehouse.
        builder.HasIndex(x => new { x.WarehouseId, x.ProductId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        new AuditedEntityConfiguration<Stock>().Configure(builder);
    }
}
