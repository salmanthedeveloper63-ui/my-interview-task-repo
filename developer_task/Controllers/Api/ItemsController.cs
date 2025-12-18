using developer_task.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using developer_task.Data;
using System.Security.Claims;

namespace developer_task.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(ApplicationDbContext context, ILogger<ItemsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        // GET: api/items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Item>>> GetItems()
        {
            var userId = GetUserId();
            var items = await _context.Items
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return Ok(new { success = true, data = items, count = items.Count });
        }

        // GET: api/items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> GetItem(int id)
        {
            var userId = GetUserId();
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (item == null)
                return NotFound(new { success = false, message = "Item not found" });

            return Ok(new { success = true, data = item });
        }

        // POST: api/items
        [HttpPost]
        public async Task<ActionResult<Item>> CreateItem(Item item)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState });

            item.UserId = GetUserId();
            item.CreatedAt = DateTime.UtcNow;

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            _logger.LogInformation("API: Item created: {ItemId}", item.Id);

            return CreatedAtAction(nameof(GetItem),
                new { id = item.Id },
                new { success = true, data = item });
        }

        // PUT: api/items/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, Item item)
        {
            if (id != item.Id)
                return BadRequest(new { success = false, message = "ID mismatch" });

            var userId = GetUserId();
            var existingItem = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (existingItem == null)
                return NotFound(new { success = false, message = "Item not found" });

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.Price = item.Price;
            existingItem.Quantity = item.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("API: Item updated: {ItemId}", id);

            return Ok(new { success = true, data = existingItem });
        }

        // DELETE: api/items/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var userId = GetUserId();
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (item == null)
                return NotFound(new { success = false, message = "Item not found" });

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            _logger.LogInformation("API: Item deleted: {ItemId}", id);

            return Ok(new { success = true, message = "Item deleted successfully" });
        }
    }
}