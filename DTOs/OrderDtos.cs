using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public record OrderItemReadDto(Guid Id, Guid ProductId, int Quantity, decimal UnitPrice);

public record OrderReadDto(
    Guid Id,
    Guid CustomerId,
    DateTime OrderDateUtc,
    decimal Total,
    string Status,
    List<OrderItemReadDto> Items,
    byte[]? RowVersion
);

public class OrderCreateDto
{
    [Required]
    public Guid CustomerId { get; set; }

    [MinLength(1)]
    public List<OrderItemCreateDto> Items { get; set; } = new();
}

public class OrderItemCreateDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, 1000000)]
    public int Quantity { get; set; }
}

public class OrderUpdateDto
{
    public Guid? CustomerId { get; set; }
    [RegularExpression("Pending|Paid|Shipped|Completed|Cancelled")]
    public string? Status { get; set; }
    public byte[]? RowVersion { get; set; }
}
