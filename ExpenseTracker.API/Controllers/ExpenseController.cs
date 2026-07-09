using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ExpenseController : ControllerBase
{

    private readonly ExpenseTrackerDBContext _dbContext;
    private readonly ILogger<ExpenseController> _logger;

    public ExpenseController(ExpenseTrackerDBContext dbContext, ILogger<ExpenseController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    #region CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ExpenseDtoCreate dto, CancellationToken ct)
    {
        try
        {
            if (dto.ItemId != null)
            {
                var itemExists = await _dbContext.Items
                .AnyAsync(c => c.Id == dto.ItemId, ct);

                if (!itemExists)
                {
                    return NotFound($"Item with Id: {dto.ItemId} not found.");
                }
            }


            var entity = new ExpenseEntity
            {
                Id = Guid.NewGuid(),
                ItemId = dto.ItemId,       // ensure this column is nullable in the DB
                Cost = dto.Cost,
                Date = dto.Date.ToUtcSafe()
            };

            _dbContext.Expenses.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create expense. Payload: {@Dto}", dto);
            return Problem("Failed to create expense.", statusCode: 500);
        }
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> CreateBulk([FromBody] List<ExpenseDtoCreate> dtos, CancellationToken ct)
    {
        try
        {
            if (dtos.Count == 0)
                return BadRequest("No expenses provided.");

            // Validate all referenced ItemIds
            var itemIds = dtos
                .Where(x => x.ItemId.HasValue)
                .Select(x => x.ItemId!.Value)
                .Distinct()
                .ToList();

            var existingItemIds = await _dbContext.Items
                .Where(i => itemIds.Contains(i.Id))
                .Select(i => i.Id)
                .ToListAsync(ct);

            var missingIds = itemIds.Except(existingItemIds).ToList();

            if (missingIds.Any())
            {
                return NotFound($"Items not found: {string.Join(", ", missingIds)}");
            }

            var entities = dtos.Select(dto => new ExpenseEntity
            {
                Id = Guid.NewGuid(),
                ItemId = dto.ItemId,
                Cost = dto.Cost,
                Date = dto.Date.ToUtcSafe()
            }).ToList();

            _dbContext.Expenses.AddRange(entities);
            await _dbContext.SaveChangesAsync(ct);

            return Ok(entities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create expenses.");
            return Problem("Failed to create expenses.", statusCode: 500);
        }
    }

    #endregion

    #region READ

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseDtoRead>>> GetAll(CancellationToken ct)
    {
        var data = await _dbContext.Expenses
            .AsNoTracking()
            .Select(e => new ExpenseDtoRead(
                e.Id,
                e.ItemId,
                e.Cost,
                e.Date,
                e.Item != null ? e.Item.Name : null))
            .ToListAsync(ct);

        return Ok(data);
    }

    [HttpGet("{id:guid}")]
public async Task<ActionResult<ExpenseDtoRead>> GetById(Guid id, CancellationToken ct)
{
    var expense = await _dbContext.Expenses
        .AsNoTracking()
        .Where(e => e.Id == id)
        .Select(e => new ExpenseDtoRead(
            e.Id,
            e.ItemId,
            e.Cost,
            e.Date,
            e.Item != null ? e.Item.Name : null))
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
    public async Task<ActionResult<ExpenseDtoUpdate>> Update(ExpenseDtoUpdate dto, CancellationToken ct)
    {
        if (dto.Id.Equals(Guid.Empty))
        {
            return BadRequest("ID required.");
        }
        else 
        {
            var expenseExists = await _dbContext.Expenses
                .AnyAsync(e => e.Id == dto.Id, ct);

            if (!expenseExists)
            {
                return NotFound($"Expense with Id: {dto.Id} not found.");
            }
        }

        if (dto.ItemId != null)
        {
            var itemExists = await _dbContext.Items
            .AnyAsync(c => c.Id == dto.ItemId, ct);

            if (!itemExists)
            {
                return NotFound($"Item with Id: {dto.ItemId} not found.");
            }
        }

        var Expense = new ExpenseEntity
        {
            Id = dto.Id,
            ItemId = dto.ItemId,
            Cost = dto.Cost,
            Date = dto.Date,
        };

        _dbContext.Expenses.Update(Expense);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = Expense.Id }, Expense);
    }
    #endregion

    #region DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ExpenseToDelete = await _dbContext.Expenses.FindAsync(id);
        if (ExpenseToDelete != null)
        {
            _dbContext.Expenses.Remove(ExpenseToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
        else
        {
            return NotFound($"No Expense was found with the ID: {id}");
        }
    #endregion
    }
}
