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
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerReadDto>>> GetAll()
    {
        var items = await _db.Customers.AsNoTracking().OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToListAsync();
        return Ok(items.Select(c => c.ToReadDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerReadDto>> GetById(Guid id)
    {
        var entity = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return entity is null ? NotFound() : Ok(entity.ToReadDto());
    }

    [HttpPost]
    public async Task<ActionResult<CustomerReadDto>> Create([FromBody] CustomerCreateDto dto)
    {
        var entity = new Customer { FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, Phone = dto.Phone };
        _db.Customers.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToReadDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CustomerCreateDto dto)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();
        entity.FirstName = dto.FirstName;
        entity.LastName = dto.LastName;
        entity.Email = dto.Email;
        entity.Phone = dto.Phone;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(Problem(title: "Concurrency conflict")); }
        return NoContent();
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] JsonPatchDocument<CustomerUpdateDto> patchDoc)
    {
        if (patchDoc is null) return BadRequest();
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();

        var dto = new CustomerUpdateDto { FirstName = entity.FirstName, LastName = entity.LastName, Email = entity.Email, Phone = entity.Phone, RowVersion = entity.RowVersion };
        patchDoc.ApplyTo(dto, ModelState);
        if (!TryValidateModel(dto)) return ValidationProblem(ModelState);

        entity.UpdateFromDto(dto);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict(Problem(title: "Concurrency conflict")); }
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();

        var hasOrders = await _db.Orders.AnyAsync(o => o.CustomerId == id);
        if (hasOrders) return Conflict(Problem(title: "Customer in use", detail: "Cannot delete a customer that has orders."));

        _db.Customers.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
