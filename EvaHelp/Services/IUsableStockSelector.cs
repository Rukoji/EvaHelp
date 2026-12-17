
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IUsableStockSelector
    {
        IReadOnlyList<FoodItem> SelectUsable(IEnumerable<FoodItem> inventory);
    }
}