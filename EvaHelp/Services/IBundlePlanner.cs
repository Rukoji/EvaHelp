using EvaHelp.Models;
using EvaHelp.ViewModels;

namespace EvaHelp.Services
{
    public interface IBundlePlanner
    {
        BundlePlanResult Plan(IEnumerable<FoodItem> inventory, BundlePlanRequest request);
    }
}