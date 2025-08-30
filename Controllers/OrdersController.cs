using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.JsonPatch;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Mappers;
using ShopApi.Models;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderReadDto>>> GetAll()
    {
        var items = await _db.Orders
            .Include(o => o.Items)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDateUtc)
            .ToListAsync();

        return Ok(items.Select(o => o.ToReadDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderReadDto>> GetById(Guid id)
    {
        var entity = await _db.Orders.Include(o => o.Items).AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        return entity is null ? NotFound() : Ok(entity.ToReadDto());
    }

    [HttpPost]
    public async Task<ActionResult<OrderReadDto>> Create([FromBody] OrderCreateDto dto)
    {
        var customer = await _db.Customers.FindAsync(dto.CustomerId);
        if (customer is null) return BadRequest(Problem(title: "Invalid customer", detail: "CustomerId does not exist"));

        if (dto.Items is null || dto.Items.Count == 0) return BadRequest(Problem(title: "No items", detail: "Order must contain at least one item"));

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
        if (products.Count != productIds.Count) return BadRequest(Problem(title: "Invalid products", detail: "One or more ProductId values do not exist"));

        var order = new Order { CustomerId = dto.CustomerId, Status = OrderStatus.Pending, OrderDateUtc = DateTime.UtcNow };

        foreach (var item in dto.Items)
        {
            var prod = products.First(p => p.Id == item.ProductId);
            order.Items.Add(new OrderItem
            {
                ProductId = prod.Id,
                Quantity = item.Quantity,
                UnitPrice = prod.Price
            });
        }
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order.ToReadDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrderUpdateDto dto)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (dto.CustomerId is not null)
        {
            var exists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId.Value);
            if (!exists) return BadRequest(Problem(title: "Invalid customer"));
            order.CustomerId = dto.CustomerId.Value;
        }

        if (dto.Status is not null && Enum.TryParse<OrderStatus>(dto.Status, out var st))
        {
            order.Status = st;
        }

        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(Problem(title: "Concurrency conflict")); }
        return NoContent();
    }

    // Simple PATCH that allows changing Status only (extend as needed)
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> PatchStatus(Guid id, [FromBody] JsonPatchDocument<OrderUpdateDto> patchDoc)
    {
        if (patchDoc is null) return BadRequest();
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        var dto = new OrderUpdateDto { Status = order.Status.ToString(), RowVersion = order.RowVersion };
        patchDoc.ApplyTo(dto, ModelState);
        if (!TryValidateModel(dto)) return ValidationProblem(ModelState);

        if (dto.Status is not null && Enum.TryParse<OrderStatus>(dto.Status, out var st))
        {
            order.Status = st;
        }

        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(Problem(title: "Concurrency conflict")); }
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
