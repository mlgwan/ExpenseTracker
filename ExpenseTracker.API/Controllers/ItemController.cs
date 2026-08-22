using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ItemDtoCreate dto)
    {
        var id = await _itemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemDtoRead>>> GetAll()
        => Ok(await _itemService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ItemDtoRead>> GetById(Guid id)
        => Ok(await _itemService.GetByIdAsync(id));

    [HttpGet("categoryId:{categoryId:guid}")]
    public async Task<ActionResult<IEnumerable<ItemDtoRead>>> GetByCategoryId(Guid categoryId)
        => Ok(await _itemService.GetByCategoryIdAsync(categoryId));

    [HttpPut]
    public async Task<IActionResult> Update(ItemDtoUpdate dto)
    {
        await _itemService.UpdateAsync(dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _itemService.DeleteAsync(id);
        return Ok();
    }
}
