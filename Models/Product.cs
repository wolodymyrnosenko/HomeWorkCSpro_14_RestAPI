using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

public class Product : BaseEntity
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999999999.99)]
    public decimal Price { get; set; }

    [Required]
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    [MaxLength(64)]
    public string? Sku { get; set; }

    [Range(0, 1000000)]
    public int Stock { get; set; } = 0;

    public bool IsActive { get; set; } = true;
}
