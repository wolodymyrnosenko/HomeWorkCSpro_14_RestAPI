using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

public class Order : BaseEntity
{
    [Required]
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 9999999999999.99)]
    public decimal Total { get; set; } = 0m;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
