using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public record CustomerReadDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    byte[]? RowVersion
);

public record CustomerCreateDto(
    [property: Required, MaxLength(100)] string FirstName,
    [property: Required, MaxLength(100)] string LastName,
    [property: EmailAddress, MaxLength(200)] string? Email,
    [property: Phone, MaxLength(30)] string? Phone
);

public class CustomerUpdateDto
{
    [MaxLength(100)]
    public string? FirstName { get; set; }
    [MaxLength(100)]
    public string? LastName { get; set; }
    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }
    [Phone, MaxLength(30)]
    public string? Phone { get; set; }
    public byte[]? RowVersion { get; set; }
}
