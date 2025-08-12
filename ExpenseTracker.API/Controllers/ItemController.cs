using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemController : ControllerBase
{

    private readonly ExpenseTrackerDBContext _dbContext;
    private readonly ILogger<ItemController> _logger;

    public ItemController(ExpenseTrackerDBContext dbContext, ILogger<ItemController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    #region CREATE
    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Create(ItemDtoCreate dto, CancellationToken ct)
    {
        var itemCategoryExists = await _dbContext.ItemCategories
            .AnyAsync(c => c.Id == dto.ItemCategoryId, ct);

        if (!itemCategoryExists)
            return NotFound("ItemCategory not found.");

        var item = new ItemEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            ItemCategoryId = dto.ItemCategoryId
        };

        _dbContext.Items.Add(item);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
    #endregion

    #region READ
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemDtoRead>>> GetAll(CancellationToken ct)
    {
        var data = await _dbContext.Items
            .AsNoTracking()
            .Select(i => new ItemDtoRead(
                i.Id,
                i.Name,
                i.ItemCategoryId,
                i.ItemCategory != null ? i.ItemCategory.Name : null))
            .ToListAsync(ct);

        return Ok(data);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ItemDtoRead>> GetById(Guid id, CancellationToken ct)
    {
        var item = await _dbContext.Items
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new ItemDtoRead(
                i.Id,
                i.Name,
                i.ItemCategoryId,
                i.ItemCategory != null ? i.ItemCategory.Name : null))
                    .FirstOrDefaultAsync(ct);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpGet("categoryId:{categoryId:guid}")]
    public async Task<ActionResult<IEnumerable<ItemDtoRead>>> GetByCategoryId(Guid categoryId, CancellationToken ct)
    {
        var data = await _dbContext.Items
            .AsNoTracking()
            .Where(i => i.ItemCategoryId == categoryId)
            .ToListAsync(ct);
        return Ok(data);
    }


    #endregion

    #region UPDATE
    [HttpPut]
    public async Task<ActionResult<ItemDtoUpdate>> Update(ItemDtoUpdate dto, CancellationToken ct)
    {
        if (dto.Id.Equals(Guid.Empty))
        {
            return BadRequest("ID required.");
        }
        else
        {
            var itemExists = await _dbContext.Items
                .AnyAsync(e => e.Id == dto.Id, ct);

            if (!itemExists)
            {
                return NotFound($"Item with Id: {dto.Id} not found.");
            }
        }

        if (!dto.ItemCategoryId.Equals(Guid.Empty))
        {
            var itemCategoryExists = await _dbContext.ItemCategories
            .AnyAsync(c => c.Id == dto.ItemCategoryId, ct);

            if (!itemCategoryExists)
            {
                return NotFound($"Item Category with Id: {dto.ItemCategoryId} not found.");
            }
        }

        var Item = new ItemEntity
        {
            Id = dto.Id,
            Name = dto.Name,
            ItemCategoryId = dto.ItemCategoryId,
        };

        _dbContext.Items.Update(Item);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = Item.Id }, Item);
    }
    #endregion

    #region DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var itemToDelete = await _dbContext.Items.FindAsync(id);
        if (itemToDelete != null)
        {
            _dbContext.Items.Remove(itemToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
        else
        {
            return NotFound($"No item was found with the ID: {id}");
        }
        #endregion
    }
}
