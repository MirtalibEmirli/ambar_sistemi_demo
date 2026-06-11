namespace Domain.Common.Entities;

/// <summary>
/// Entities implementing this interface are never physically removed.
/// The global query filter hides rows where <see cref="IsDeleted"/> is true.
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
}
