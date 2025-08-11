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

        [HttpGet(Name = "GetItems")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _dbContext.Items.ToListAsync();

            return Ok(items);
        }
    }
}
