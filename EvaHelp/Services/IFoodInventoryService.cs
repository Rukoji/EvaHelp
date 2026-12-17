
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IFoodInventoryService
    {
        Task<List<FoodItem>> GetAllAsync();
        Task CreateAsync(FoodItem item);
        Task<bool> EditAsync(FoodItem updated, string performedBy);   // false = not found
        Task<bool> DeleteAsync(int id, string performedBy);           // false = not found
    }
}