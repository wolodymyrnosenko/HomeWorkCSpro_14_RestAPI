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
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryReadDto>>> GetAll()
    {
        var items = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return Ok(items.Select(c => c.ToReadDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryReadDto>> GetById(Guid id)
    {
        var entity = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return entity is null ? NotFound() : Ok(entity.ToReadDto());
    }

    [HttpPost]
    public async Task<ActionResult<CategoryReadDto>> Create([FromBody] CategoryCreateDto dto)
    {
        var entity = new Category { Name = dto.Name };
        _db.Categories.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToReadDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CategoryCreateDto dto)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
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

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] JsonPatchDocument<CategoryUpdateDto> patchDoc)
    {
        if (patchDoc is null) return BadRequest();
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();

        var dto = new CategoryUpdateDto { Name = entity.Name, RowVersion = entity.RowVersion };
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
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null) return NotFound();

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts) return Conflict(Problem(title: "Category in use", detail: "Cannot delete a category that has products."));

        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
