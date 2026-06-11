namespace Application.Dtos.RoleDtos;

/// <summary>Read model for a security role.</summary>
public class GetRoleDto
{
    public int Id { get; set; }
    public string RoleName { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
