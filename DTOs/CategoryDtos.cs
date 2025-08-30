using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public record CategoryReadDto(Guid Id, string Name, byte[]? RowVersion);

public record CategoryCreateDto([property: Required, MaxLength(100)] string Name);

public class CategoryUpdateDto
{
    [MaxLength(100)]
    public string? Name { get; set; }
    public byte[]? RowVersion { get; set; }
}
