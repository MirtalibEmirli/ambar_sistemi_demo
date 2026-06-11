using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Application user. Uses a <c>Guid</c> primary key — this is why all audit
/// user-id fields across the model are <c>Guid?</c>.
/// </summary>
public class User : BaseAuditedEntity<Guid>
{
    public string Name { get; set; } = default!;
    public string? Surname { get; set; }
    public string Email { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public string? EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
