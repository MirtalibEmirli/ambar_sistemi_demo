namespace Domain.Common.Entities;

/// <summary>
/// Audited base class without user attribution (timestamps + soft delete only).
/// Kept for completeness; the warehouse entities use <see cref="BaseAuditedEntity{TKey}"/>.
/// </summary>
public abstract class BaseTimestampedEntity<TKey> : BaseEntity<TKey>,
    IHasCreationTime, IHasModificationTime, IHasDeletionTime, ISoftDelete
{
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public bool IsDeleted { get; set; }
}
