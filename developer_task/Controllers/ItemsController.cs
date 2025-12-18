using developer_task.Models;
using developer_task.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using developer_task.Data;
using System.Security.Claims;

namespace developer_task.Controllers
{
    [Authorize]
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CacheService _cache;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(
            ApplicationDbContext context,
            CacheService cache,
            ILogger<ItemsController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        // GET: Items
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var cacheKey = $"user_items_{userId}";

            var items = await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                return await _context.Items
                    .Where(i => i.UserId == userId)
                    .OrderByDescending(i => i.CreatedAt)
                    .ToListAsync();
            }, TimeSpan.FromMinutes(5));

            return View(items);
        }

        // GET: Items/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Items/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item)
        {
            if (!ModelState.IsValid)
                return View(item);

            item.UserId = GetUserId();
            item.CreatedAt = DateTime.UtcNow;

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            var cacheKey = $"user_items_{item.UserId}";
            _cache.Remove(cacheKey);

            _logger.LogInformation("Item created: {ItemId}", item.Id);
            TempData["SuccessMessage"] = "Item created successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Items/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Items/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Item item)
        {
            if (id != item.Id)
                return BadRequest();

            var userId = GetUserId();
            var existingItem = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (existingItem == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(item);

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.Price = item.Price;
            existingItem.Quantity = item.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var cacheKey = $"user_items_{userId}";
            _cache.Remove(cacheKey);

            TempData["SuccessMessage"] = "Item updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Items/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (item == null)
                return NotFound();

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            var cacheKey = $"user_items_{userId}";
            _cache.Remove(cacheKey);

            _logger.LogInformation("Item deleted: {ItemId}", id);
            TempData["SuccessMessage"] = "Item deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Items/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetUserId();
            var item = await _context.Items
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

            if (item == null)
                return NotFound();

            return View(item);
        }
    }
}