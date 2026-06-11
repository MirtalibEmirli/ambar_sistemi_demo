namespace Domain.Common.Entities;

/// <summary>
/// The primary base class for all NextWareHouse entities.
/// Provides full audit (creation / modification / deletion) plus soft delete.
/// Audit user ids are <c>Guid?</c> because the User entity uses a Guid key.
/// </summary>
public abstract class BaseAuditedEntity<TKey> : BaseEntity<TKey>,
    ICreationAudited, IModificationAudited, IDeletionAudited, ISoftDelete
{
    public DateTime CreatedDate { get; set; }
    public Guid? CreatedUserId { get; set; }

    public DateTime? LastModifiedDate { get; set; }
    public Guid? LastModifiedUserId { get; set; }

    public DateTime? DeletedDate { get; set; }
    public Guid? DeletedUserId { get; set; }

    public bool IsDeleted { get; set; }
}
