using EvaHelp.Models;
using EvaHelp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EvaHelp.Controllers
{
    [Authorize]
    public class FoodInventoryController : Controller
    {
        private readonly IFoodInventoryService _inventory;
        private readonly IInventoryLogReader _history;

        public FoodInventoryController(IFoodInventoryService inventory, IInventoryLogReader history)
        {
            _inventory = inventory;
            _history = history;
        }

        private string CurrentUser => User.Identity?.Name ?? "Unknown";

        // GET: /FoodInventory
        public async Task<IActionResult> Index() =>
            View(await _inventory.GetAllAsync());

        // POST: /FoodInventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FoodItem foodItem)
        {
            if (!ModelState.IsValid)
                return View("Index", await _inventory.GetAllAsync());

            await _inventory.CreateAsync(foodItem);
            return RedirectToAction(nameof(Index));
        }

        // POST: /FoodInventory/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FoodItem foodItem)
        {
            if (!ModelState.IsValid)
                return View("Index", await _inventory.GetAllAsync());

            var found = await _inventory.EditAsync(foodItem, CurrentUser);
            if (!found) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // POST: /FoodInventory/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var found = await _inventory.DeleteAsync(id, CurrentUser);
            if (!found) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // GET: /FoodInventory/History
        public async Task<IActionResult> History() =>
            View(await _history.GetNewestFirstAsync());
    }
}