using System.ComponentModel.DataAnnotations;

namespace ShopApi.Models;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedUtc { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
