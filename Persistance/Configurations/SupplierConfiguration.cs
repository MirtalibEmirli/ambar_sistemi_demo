using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistance.Configurations.BaseConfiguration;

namespace Persistance.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(250);
        builder.Property(x => x.TaxNumber).HasMaxLength(50);
        builder.Property(x => x.PhoneNumber).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => x.Name).HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => x.TaxNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [TaxNumber] IS NOT NULL");

        new AuditedEntityConfiguration<Supplier>().Configure(builder);
    }
}
