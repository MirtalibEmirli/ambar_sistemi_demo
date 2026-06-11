using Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistance.Configurations.BaseConfiguration;

/// <summary>
/// Configures the audit columns shared by every <see cref="BaseAuditedEntity{TKey}"/>.
/// Invoked at the end of each entity configuration:
/// <c>new AuditedEntityConfiguration&lt;T&gt;().Configure(builder);</c>
/// </summary>
public sealed class AuditedEntityConfiguration<TEntity>
    where TEntity : class, ICreationAudited, IModificationAudited, IDeletionAudited, ISoftDelete
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property(e => e.CreatedDate).IsRequired();
        builder.Property(e => e.CreatedUserId);
        builder.Property(e => e.LastModifiedDate);
        builder.Property(e => e.LastModifiedUserId);
        builder.Property(e => e.DeletedDate);
        builder.Property(e => e.DeletedUserId);
        builder.Property(e => e.IsDeleted).IsRequired().HasDefaultValue(false);

        // Helps every soft-delete-filtered query stay index-friendly.
        builder.HasIndex(e => e.IsDeleted);
    }
}
