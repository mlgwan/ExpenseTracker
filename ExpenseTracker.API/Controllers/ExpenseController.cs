using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.Expense;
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
    public async Task<IActionResult> Create(CreateExpenseDto dto, CancellationToken ct)
    {
        if (dto.ItemId != null) {
            var itemExists = await _dbContext.Items
            .AnyAsync(c => c.Id == dto.ItemId, ct);

            if (!itemExists)
            {
                return NotFound("ItemCategory not found.");
            }
                
        }
        

        var Expense = new ExpenseEntity
        {
            Id = Guid.NewGuid(),
            ItemId = dto.ItemId,
            Cost = dto.Cost,
            Date = dto.Date,
        };

        _dbContext.Expenses.Add(Expense);
        await _dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = Expense.Id }, Expense);
    }
    #endregion

    #region READ

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadExpenseDto>>> GetAll(CancellationToken ct)
    {
        var data = await _dbContext.Expenses
            .AsNoTracking()
            .Select(e => new ReadExpenseDto(
                e.Id,
                e.ItemId,
                e.Cost,
                e.Date,
                e.Item != null ? e.Item.Name : null))
            .ToListAsync(ct);

        return Ok(data);
    }

    [HttpGet("{id:guid}")]
public async Task<ActionResult<ReadExpenseDto>> GetById(Guid id, CancellationToken ct)
{
    var expense = await _dbContext.Expenses
        .AsNoTracking()
        .Where(e => e.Id == id)
        .Select(e => new ReadExpenseDto(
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
