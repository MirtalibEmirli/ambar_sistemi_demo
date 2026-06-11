using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Join entity assigning a <see cref="Role"/> to a <see cref="User"/>.
/// </summary>
public class UserRole : BaseAuditedEntity<int>
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public Role? Role { get; set; }
}
