using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemCategoryController : ControllerBase
{
    private readonly IItemCategoryService _itemCategoryService;

    public ItemCategoryController(IItemCategoryService itemCategoryService)
    {
        _itemCategoryService = itemCategoryService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ItemCategoryDtoCreate dto)
    {
        await _itemCategoryService.CreateAsync(dto);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemCategoryDtoRead>>> GetAll()
        => Ok(await _itemCategoryService.GetAllAsync());

    [HttpGet("id/{id:guid}")]
    public async Task<ActionResult<ItemCategoryDtoRead>> GetById(Guid id)
    {
        var category = await _itemCategoryService.GetByIdAsync(id);
        return category is null ? NotFound() : Ok(category);
    }

    [HttpGet("name/{name}")]
    public async Task<ActionResult<ItemCategoryDtoRead>> GetByName(string name)
    {
        var category = await _itemCategoryService.GetByNameAsync(name);
        return category is null ? NotFound() : Ok(category);
    }

    [HttpPut]
    public async Task<IActionResult> Update(ItemCategoryDtoUpdate dto)
    {
        await _itemCategoryService.UpdateAsync(dto);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _itemCategoryService.DeleteAsync(id);
        return Ok();
    }
}
