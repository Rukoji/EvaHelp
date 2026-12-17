
using EvaHelp.Models;
namespace EvaHelp.Services
{
    // In stock, not expired, soonest-expiring first (FIFO)
    public class UsableStockSelector : IUsableStockSelector
    {
        public IReadOnlyList<FoodItem> SelectUsable(IEnumerable<FoodItem> inventory) =>
            inventory
                .Where(i => i.Quantity > 0 && !i.IsExpired())
                .OrderBy(i => i.ExpirationDate)
                .ToList();
    }
}