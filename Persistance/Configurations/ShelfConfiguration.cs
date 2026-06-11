using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistance.Configurations.BaseConfiguration;

namespace Persistance.Configurations;

public class ShelfConfiguration : IEntityTypeConfiguration<Shelf>
{
    public void Configure(EntityTypeBuilder<Shelf> builder)
    {
        builder.ToTable("Shelves");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.RackId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(x => x.Rack)
            .WithMany(r => r.Shelves)
            .HasForeignKey(x => x.RackId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.RackId, x.Code })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        new AuditedEntityConfiguration<Shelf>().Configure(builder);
    }
}
