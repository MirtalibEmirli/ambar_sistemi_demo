namespace Domain.Common.Entities;

/// <summary>
/// Root base class for every entity. Carries the strongly-typed primary key.
/// </summary>
/// <typeparam name="TKey">Primary key type (<c>int</c> for most entities, <c>Guid</c> for User).</typeparam>
public abstract class BaseEntity<TKey> : IEntity
{
    public TKey Id { get; set; } = default!;
}
