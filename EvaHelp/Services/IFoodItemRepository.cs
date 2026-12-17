
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IFoodItemRepository
    {
        Task<List<FoodItem>> GetAllAsync();
        Task<FoodItem?> FindAsync(int id);
        Task AddAsync(FoodItem item);
        void Remove(FoodItem item);
    }
}