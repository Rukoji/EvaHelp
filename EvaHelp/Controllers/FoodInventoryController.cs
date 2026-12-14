using EvaHelp.Data;
using EvaHelp.Models;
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

                existingItem.ItemName = foodItem.ItemName;
                existingItem.Category = foodItem.Category;
                existingItem.Quantity = foodItem.Quantity;
                existingItem.Unit = foodItem.Unit;
                existingItem.ExpirationDate = foodItem.ExpirationDate;
                existingItem.StorageLocation = foodItem.StorageLocation;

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
            if (item != null)
            {
                _context.FoodItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
