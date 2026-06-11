using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistance.Configurations.BaseConfiguration;

namespace Persistance.Configurations;

public class WarehouseSectionConfiguration : IEntityTypeConfiguration<WarehouseSection>
{
    public void Configure(EntityTypeBuilder<WarehouseSection> builder)
    {
        builder.ToTable("WarehouseSections");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.WarehouseId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(x => x.Warehouse)
            .WithMany(w => w.Sections)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.WarehouseId, x.Code })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        new AuditedEntityConfiguration<WarehouseSection>().Configure(builder);
    }
}
