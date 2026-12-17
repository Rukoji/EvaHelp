using EvaHelp.Models;

namespace EvaHelp.Services
{
    public interface IFoodItemRepository
    {
        Task<List<FoodItem>> GetAllAsync();
    }
}