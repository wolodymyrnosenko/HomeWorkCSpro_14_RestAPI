using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

public class OrderItem : BaseEntity
{
    [Required]
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    [Range(1, 1000000)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999999999.99)]
    public decimal UnitPrice { get; set; }
}
