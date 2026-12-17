// Services/BundlePlanner.cs
using EvaHelp.Models;
using EvaHelp.ViewModels;
namespace EvaHelp.Services
{
    // Coordinates the pieces; does no counting, filtering or ranking itself
    public class BundlePlanner : IBundlePlanner
    {
        private const int MaxListableCombinations = 50_000;

        private readonly IUsableStockSelector _stockSelector;
        private readonly ICombinationCalculator _combinations;
        private readonly IPermutationCalculator _permutations;
        private readonly IMultiplicationPrincipleCalculator _multiplication;
        private readonly IBundleSuggester _suggester;

        public BundlePlanner(
            IUsableStockSelector stockSelector,
            ICombinationCalculator combinations,
            IPermutationCalculator permutations,
            IMultiplicationPrincipleCalculator multiplication,
            IBundleSuggester suggester)
        {
            _stockSelector = stockSelector;
            _combinations = combinations;
            _permutations = permutations;
            _multiplication = multiplication;
            _suggester = suggester;
        }

        public BundlePlanResult Plan(IEnumerable<FoodItem> inventory, BundlePlanRequest request)
        {
            var available = _stockSelector.SelectUsable(inventory);
            int n = available.Count;
            int k = request.ItemsPerBundle;

            var combinationCount = _combinations.Calculate(n, k);
            var permutationCount = _permutations.Calculate(n, k);

            var itemsPerCategory = available
                .GroupBy(i => i.Category)
                .Select(g => g.Count())
                .ToList();

            bool tooMany = combinationCount > MaxListableCombinations;

            IReadOnlyList<SuggestedBundle> suggestions = (combinationCount > 0 && !tooMany)
                ? _suggester.Suggest(available, k, request.FamiliesToServe)
                : Array.Empty<SuggestedBundle>();

            return new BundlePlanResult
            {
                AvailableItemTypes = n,
                TotalCombinations = combinationCount,
                TotalPermutations = permutationCount,
                CategoryBundleCount = _multiplication.Calculate(itemsPerCategory),
                ItemsPerCategory = itemsPerCategory,
                TooManyToList = tooMany,
                TopBundles = suggestions
            };
        }
    }
}