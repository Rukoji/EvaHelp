
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IFoodItemChangeDetector
    {
        string Describe(FoodItem before, FoodItem after);
    }
}