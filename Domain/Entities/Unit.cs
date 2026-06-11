using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Unit of measure for products (e.g. piece, kg, litre) — multilingual.
/// </summary>
public class Unit : BaseAuditedEntity<int>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string? ShortName { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
