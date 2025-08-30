using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Mappers;

public static class MappingExtensions
{
    // Product
    public static ProductReadDto ToReadDto(this Product p) =>
        new ProductReadDto(p.Id, p.Name, p.Description, p.Price, p.CategoryId, p.Sku, p.Stock, p.IsActive, p.RowVersion);

    public static void UpdateFromDto(this Product p, ProductUpdateDto dto)
    {
        p.Name = dto.Name ?? p.Name;
        p.Description = dto.Description ?? p.Description;
        if (dto.Price is not null) p.Price = dto.Price.Value;
        if (dto.CategoryId is not null) p.CategoryId = dto.CategoryId.Value;
        if (dto.Sku is not null) p.Sku = dto.Sku;
        if (dto.Stock is not null) p.Stock = dto.Stock.Value;
        if (dto.IsActive is not null) p.IsActive = dto.IsActive.Value;
    }

    // Category
    public static CategoryReadDto ToReadDto(this Category c) =>
        new CategoryReadDto(c.Id, c.Name, c.RowVersion);

    public static void UpdateFromDto(this Category c, CategoryUpdateDto dto)
    {
        if (dto.Name is not null) c.Name = dto.Name;
    }

    // Customer
    public static CustomerReadDto ToReadDto(this Customer c) =>
        new CustomerReadDto(c.Id, c.FirstName, c.LastName, c.Email, c.Phone, c.RowVersion);

    public static void UpdateFromDto(this Customer c, CustomerUpdateDto dto)
    {
        if (dto.FirstName is not null) c.FirstName = dto.FirstName;
        if (dto.LastName is not null) c.LastName = dto.LastName;
        if (dto.Email is not null) c.Email = dto.Email;
        if (dto.Phone is not null) c.Phone = dto.Phone;
    }

    // Order
    public static OrderReadDto ToReadDto(this Order o) =>
        new OrderReadDto(
            o.Id,
            o.CustomerId,
            o.OrderDateUtc,
            o.Total,
            o.Status.ToString(),
            o.Items.Select(i => new OrderItemReadDto(i.Id, i.ProductId, i.Quantity, i.UnitPrice)).ToList(),
            o.RowVersion
        );
}
