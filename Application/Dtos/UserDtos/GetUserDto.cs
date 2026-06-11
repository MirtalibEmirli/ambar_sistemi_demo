namespace Application.Dtos.UserDtos;

/// <summary>Read model for a user, including assigned active role names.</summary>
public class GetUserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Surname { get; set; }
    public string Email { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public bool IsEmailVerified { get; set; }
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedDate { get; set; }
}
