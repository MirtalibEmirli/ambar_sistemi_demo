using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Self-referencing product category tree (multilingual names).
/// </summary>
public class ProductCategory : BaseAuditedEntity<int>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public int? ParentId { get; set; }
    public bool IsActive { get; set; } = true;

    public ProductCategory? Parent { get; set; }
    public ICollection<ProductCategory> Children { get; set; } = new List<ProductCategory>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
