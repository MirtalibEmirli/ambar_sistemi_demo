namespace Domain.Common.Entities;

/// <summary>
/// Base marker for any audited entity. The DbContext discovers audited entities
/// through this interface (<c>ChangeTracker.Entries&lt;IAudited&gt;()</c>) and
/// stamps the audit fields automatically inside SaveChangesAsync.
/// </summary>
public interface IAudited
{
}

public interface IHasCreationTime : IAudited
{
    DateTime CreatedDate { get; set; }
}

public interface ICreationAudited : IHasCreationTime
{
    Guid? CreatedUserId { get; set; }
}

public interface IHasModificationTime : IAudited
{
    DateTime? LastModifiedDate { get; set; }
}

public interface IModificationAudited : IHasModificationTime
{
    Guid? LastModifiedUserId { get; set; }
}

public interface IHasDeletionTime : IAudited
{
    DateTime? DeletedDate { get; set; }
}

public interface IDeletionAudited : IHasDeletionTime
{
    Guid? DeletedUserId { get; set; }
}
