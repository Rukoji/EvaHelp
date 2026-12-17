using EvaHelp.Data;
using EvaHelp.Models;
using EvaHelp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace EvaHelp.Controllers
{
    [Authorize]
    public class FoodInventoryController : Controller
    {
        private readonly AppDbContext _context;


        public FoodInventoryController(AppDbContext context)
        {
            _context = context;
        }


        // GET: /FoodInventory
        public async Task<IActionResult> Index()
        {
            var items = await _context.FoodItems
                .OrderBy(f => f.ExpirationDate)
                .ToListAsync();
            return View(items);
        }

        // POST: /FoodInventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FoodItem foodItem)
        {
            if (ModelState.IsValid)
            {
                _context.FoodItems.Add(foodItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Reload list if validation fails
            var items = await _context.FoodItems
                .OrderBy(f => f.ExpirationDate)
                .ToListAsync();
            return View("Index", items);
        }


        // POST: /FoodInventory/Edit
        // POST: /FoodInventory/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FoodItem foodItem)
        {
            if (ModelState.IsValid)
            {
                var existingItem = await _context.FoodItems.FindAsync(foodItem.Id);
                if (existingItem == null)
                {
                    return NotFound();
                }

                // Compare old vs new values before overwriting
                var changes = new List<string>();

                if (existingItem.ItemName != foodItem.ItemName)
                    changes.Add($"Name: '{existingItem.ItemName}' → '{foodItem.ItemName}'");

                if (existingItem.Category != foodItem.Category)
                    changes.Add($"Category: '{existingItem.Category}' → '{foodItem.Category}'");

                if (existingItem.Quantity != foodItem.Quantity)
                    changes.Add($"Quantity: {existingItem.Quantity} → {foodItem.Quantity}");

                if (existingItem.Unit != foodItem.Unit)
                    changes.Add($"Unit: '{existingItem.Unit}' → '{foodItem.Unit}'");

                if (existingItem.ExpirationDate != foodItem.ExpirationDate)
                    changes.Add($"Expiration: {existingItem.ExpirationDate:MMM dd, yyyy} → {foodItem.ExpirationDate:MMM dd, yyyy}");

                if (existingItem.StorageLocation != foodItem.StorageLocation)
                    changes.Add($"Location: '{existingItem.StorageLocation ?? "None"}' → '{foodItem.StorageLocation ?? "None"}'");

                // Update existingItem
                existingItem.ItemName = foodItem.ItemName;
                existingItem.Category = foodItem.Category;
                existingItem.Quantity = foodItem.Quantity;
                existingItem.Unit = foodItem.Unit;
                existingItem.ExpirationDate = foodItem.ExpirationDate;
                existingItem.StorageLocation = foodItem.StorageLocation;

                // Add log entry
                _context.InventoryLogs.Add(new InventoryLogs
                {
                    FoodItemId = existingItem.Id,
                    ItemName = existingItem.ItemName,
                    Action = "Edit",
                    Changes = changes.Any() ? string.Join(" | ", changes) : "No field values changed",
                    PerformedBy = User.Identity?.Name ?? "Unknown",
                    TimestampUtc = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var items = await _context.FoodItems
                .OrderBy(f => f.ExpirationDate)
                .ToListAsync();
            return View("Index", items);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.FoodItems.FindAsync(id);
            if (item == null) return NotFound();

            var actor = User.Identity?.Name ?? "Unknown";

            _context.InventoryLogs.Add(new InventoryLogs // Use InventoryLogs if your class is plural
            {
                FoodItemId = item.Id,
                ItemName = item.ItemName,
                Action = "Delete",
                Changes = $"Deleted ({item.Quantity} {item.Unit}, Category: {item.Category})",
                PerformedBy = actor,
                TimestampUtc = DateTime.UtcNow
            });

            _context.FoodItems.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> History()
        {
            var logs = await _context.InventoryLogs
                .OrderByDescending(l => l.TimestampUtc)
                .AsNoTracking()
                .ToListAsync();

            return View(logs);
        }


    }
}
