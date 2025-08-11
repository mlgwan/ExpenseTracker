using ExpenseTracker.Entities;
using ExpenseTracker.Shared.DTOs.ItemCategory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers
{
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
        public async Task<IActionResult> Create(CreateItemCategoryDTO dto, CancellationToken ct)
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

        [HttpGet(Name = "GetItemCategories")]
        public async Task<IActionResult> GetAll()
        {
            var ItemCategorys = await _dbContext.ItemCategories.ToListAsync();

            return Ok(ItemCategorys);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ItemCategoryEntity>> GetById(Guid id, CancellationToken ct)
        {
            var itemCategory = await _dbContext.ItemCategories.FindAsync([id], ct);
            return itemCategory is null ? NotFound() : Ok(itemCategory);
        }

        #endregion

        #region UPDATE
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
            #endregion
        }
    }
}
