using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ExpenseDtoCreate dto)
    {
        await _expenseService.CreateAsync(dto);
        return Ok();
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> CreateBulk(List<ExpenseDtoCreate> dtos)
    {
        await _expenseService.CreateInBulkAsync(dtos);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseDtoRead>>> GetAll()
        => Ok(await _expenseService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseDtoRead>> GetById(Guid id)
        => Ok(await _expenseService.GetByIdAsync(id));

    [HttpPut]
    public async Task<IActionResult> Update(ExpenseDtoUpdate dto)
    {
        await _expenseService.UpdateAsync(dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _expenseService.DeleteAsync(id);
        return Ok();
    }
}
