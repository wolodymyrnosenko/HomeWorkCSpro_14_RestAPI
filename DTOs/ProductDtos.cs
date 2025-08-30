using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public record ProductReadDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    Guid CategoryId,
    string? Sku,
    int Stock,
    bool IsActive,
    byte[]? RowVersion
);

public record ProductCreateDto(
    [property: Required, MaxLength(200)] string Name,
    [property: MaxLength(1000)] string? Description,
    [property: Range(0, 9999999999999.99)] decimal Price,
    [property: Required] Guid CategoryId,
    [property: MaxLength(64)] string? Sku,
    [property: Range(0, 1000000)] int Stock,
    bool IsActive = true
);

public class ProductUpdateDto
{
    [MaxLength(200)]
    public string? Name { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    [Range(0, 9999999999999.99)]
    public decimal? Price { get; set; }
    public Guid? CategoryId { get; set; }
    [MaxLength(64)]
    public string? Sku { get; set; }
    [Range(0, 1000000)]
    public int? Stock { get; set; }
    public bool? IsActive { get; set; }

    // For optimistic concurrency (optional)
    public byte[]? RowVersion { get; set; }
}
