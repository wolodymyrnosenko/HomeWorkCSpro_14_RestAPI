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
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db) => _db = db;

    // GET: api/products?pageNumber=1&pageSize=20&search=mouse
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 200) pageSize = 20;

        var query = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search));
        }

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(items.Select(p => p.ToReadDto()));
    }

    // GET: api/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductReadDto>> GetById(Guid id)
    {
        var entity = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return entity is null ? NotFound() : Ok(entity.ToReadDto());
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Create([FromBody] ProductCreateDto dto)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest(Problem(title: "Invalid category", detail: "CategoryId does not exist"));

        var entity = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            Sku = dto.Sku,
            Stock = dto.Stock,
            IsActive = dto.IsActive
        };

        _db.Products.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToReadDto());
    }

    // PUT: api/products/{id} (full update)
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProductCreateDto dto)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null) return NotFound();

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        entity.CategoryId = dto.CategoryId;
        entity.Sku = dto.Sku;
        entity.Stock = dto.Stock;
        entity.IsActive = dto.IsActive;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(Problem(title: "Concurrency conflict"));
        }
        return NoContent();
    }

    // PATCH: api/products/{id}
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] JsonPatchDocument<ProductUpdateDto> patchDoc)
    {
        if (patchDoc is null) return BadRequest();

        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null) return NotFound();

        var dto = new ProductUpdateDto
        {
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            CategoryId = entity.CategoryId,
            Sku = entity.Sku,
            Stock = entity.Stock,
            IsActive = entity.IsActive,
            RowVersion = entity.RowVersion
        };

        patchDoc.ApplyTo(dto, ModelState);
        if (!TryValidateModel(dto)) return ValidationProblem(ModelState);

        // Optional concurrency check via RowVersion (not using ETag here)
        entity.UpdateFromDto(dto);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(Problem(title: "Concurrency conflict"));
        }

        return NoContent();
    }

    // DELETE: api/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null) return NotFound();

        _db.Products.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
