using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.ItemCategory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemCategoryController : ControllerBase
{

    private readonly ExpenseTrackerDBContext _dbContext;
    private readonly ILogger<ItemCategoryController> _logger;

    public ItemCategoryController(ExpenseTrackerDBContext dbContext, ILogger<ItemCategoryController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    #region CREATE
    [HttpPost]
    public async Task<IActionResult> Create(ItemCategoryDtoCreate dto, CancellationToken ct)
    {
        var itemCategory = new ItemCategoryEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        _dbContext.ItemCategories.Add(itemCategory);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = itemCategory.Id }, itemCategory);
    }
    #endregion

    #region READ

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemCategoryDtoRead>>> GetAll(CancellationToken ct)
    {
        var data = await _dbContext.ItemCategories
            .AsNoTracking()
            .Select(ic => new ItemCategoryDtoRead(
                ic.Id,
                ic.Name))
            .ToListAsync(ct);

        return Ok(data);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<ActionResult<ItemCategoryDtoRead>> GetById(Guid id, CancellationToken ct)
    {
        var expense = await _dbContext.ItemCategories
            .AsNoTracking()
            .Where(ic => ic.Id == id)
            .Select(ic => new ItemCategoryDtoRead(
                ic.Id,
                ic.Name))
            .FirstOrDefaultAsync(ct);

        if (expense is null)
        {
            return NotFound();
        }

        return Ok(expense);
    }

    [HttpGet("name/{name}")]
    public async Task<ActionResult<ItemCategoryDtoRead>> GetByName(string name, CancellationToken ct)
    {
        var expense = await _dbContext.ItemCategories
            .AsNoTracking()
            .Where(ic => ic.Name == name)
            .Select(ic => new ItemCategoryDtoRead(
                ic.Id,
                ic.Name))
            .FirstOrDefaultAsync(ct);

        if (expense is null)
        {
            return NotFound();
        }

        return Ok(expense);
    }

    #endregion

    #region UPDATE   
    [HttpPut]
    public async Task<ActionResult<ItemCategoryDtoUpdate>> Update(ItemCategoryDtoUpdate dto, CancellationToken ct)
    {
        if (dto.Id.Equals(Guid.Empty))
        {
            return BadRequest("ID required.");
        }
        else
        {
            var itemCategoryExists = await _dbContext.ItemCategories
                .AnyAsync(e => e.Id == dto.Id, ct);

            if (!itemCategoryExists)
            {
                return NotFound($"Item Category with Id: {dto.Id} not found.");
            }
        }

        var ItemCategory = new ItemCategoryEntity
        {
            Id = dto.Id,
            Name = dto.Name,
        };

        _dbContext.ItemCategories.Update(ItemCategory);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = ItemCategory.Id }, ItemCategory);
    }
    #endregion

    #region DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var itemCategoryToDelete = await _dbContext.ItemCategories.FindAsync(id);
        if (itemCategoryToDelete != null)
        {
            _dbContext.ItemCategories.Remove(itemCategoryToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
        else
        {
            return NotFound($"No itemCategory was found with the ID: {id}");
        }
        
    }
    #endregion
}
