using EvaHelp.Services;
using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EvaHelp.Controllers
{
    [Authorize]
    public class BundlePlannerController : Controller
    {
        private readonly IFoodItemRepository _items;   // use whatever FoodInventoryController uses to load items
        private readonly IBundlePlanner _planner;

        public BundlePlannerController(IFoodItemRepository items, IBundlePlanner planner)
        {
            _items = items;
            _planner = planner;
        }

        public async Task<IActionResult> Index(BundlePlanRequest request)
        {
            var viewModel = new BundlePlannerViewModel { Request = request };

            if (ModelState.IsValid)
            {
                var inventory = await _items.GetAllAsync();
                viewModel.Result = _planner.Plan(inventory, request);
            }

            return View(viewModel);
        }
    }
}