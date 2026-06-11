using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// A security role (e.g. Admin, User) assignable to users through <see cref="UserRole"/>.
/// </summary>
public class Role : BaseAuditedEntity<int>
{
    public string RoleName { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
