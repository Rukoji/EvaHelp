using EvaHelp.Models;

namespace EvaHelp.Services
{
    public static class InventoryLogic
    {
        public static List<FoodItem> SortByFifo(IEnumerable<FoodItem> items)
        {
            return items
                .OrderBy(f => f.ExpirationDate)
                .ThenBy(f => f.Id)
                .ToList();
        }
    }
}
