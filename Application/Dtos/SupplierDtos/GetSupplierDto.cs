namespace Application.Dtos.SupplierDtos;

/// <summary>
/// Read model for a supplier, returned by every supplier endpoint.
/// </summary>
public class GetSupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? TaxNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
