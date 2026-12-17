
using EvaHelp.Models;
using EvaHelp.ViewModels;
namespace EvaHelp.Services
{
    public interface IBundleSuggester
    {
        IReadOnlyList<SuggestedBundle> Suggest(IReadOnlyList<FoodItem> available, int itemsPerBundle, int familiesToServe);
    }
}