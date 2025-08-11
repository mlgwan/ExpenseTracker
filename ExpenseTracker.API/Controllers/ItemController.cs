using ExpenseTracker.Entities;
using ExpenseTracker.Shared.DTOs.Item;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers
{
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
        public async Task<IActionResult> Create(CreateItemDTO dto, CancellationToken ct)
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

        [HttpGet(Name = "GetItems")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _dbContext.Items.ToListAsync();

            return Ok(items);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ItemEntity>> GetById(Guid id, CancellationToken ct)
        {
            var item = await _dbContext.Items.FindAsync([id], ct);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion

        #region UPDATE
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
}
