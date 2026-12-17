using EvaHelp.Models;
using EvaHelp.ViewModels;

namespace EvaHelp.Services
{
    public class BundlePlanner : IBundlePlanner
    {
        private const int MaxListableCombinations = 50_000;
        private const int TopCount = 5;

        private readonly ICombinatoricsCalculator _calculator;

        public BundlePlanner(ICombinatoricsCalculator calculator)
        {
            _calculator = calculator;
        }

        public BundlePlanResult Plan(IEnumerable<FoodItem> inventory, BundlePlanRequest request)
        {
            // FIFO: soonest-expiring first; skip anything empty or expired
            var available = inventory
                .Where(i => i.Quantity > 0 && !i.IsExpired())
                .OrderBy(i => i.ExpirationDate)
                .ToList();

            int n = available.Count;
            int k = request.ItemsPerBundle;

            var combinations = _calculator.Combinations(n, k);
            var permutations = _calculator.Permutations(n, k);

            // Fundamental Counting Principle: one item from each category
            var itemsPerCategory = available
                .GroupBy(i => i.Category)
                .Select(g => g.Count())
                .ToList();
            var categoryBundles = _calculator.MultiplicationPrinciple(itemsPerCategory);

            bool tooMany = combinations > MaxListableCombinations;

            var top = new List<SuggestedBundle>();
            if (combinations > 0 && !tooMany)
            {
                top = _calculator.EnumerateCombinations(n, k)
                    .Select(indexes => indexes.Select(i => available[i]).ToList())
                    .Select(items =>
                    {
                        int bundles = items.Min(x => x.Quantity); // 1 unit of each item per bundle
                        return new SuggestedBundle
                        {
                            Items = items,
                            BundlesPossible = bundles,
                            CoveragePercent = Math.Min(100.0, 100.0 * bundles / request.FamiliesToServe),
                            UsesExpiringSoon = items.Any(x => x.IsExpiringSoon())
                        };
                    })
                    .OrderByDescending(b => b.BundlesPossible)
                    .ThenByDescending(b => b.UsesExpiringSoon)
                    .ThenBy(b => b.Items.Min(x => x.ExpirationDate))
                    .Take(TopCount)
                    .ToList();
            }

            return new BundlePlanResult
            {
                AvailableItemTypes = n,
                TotalCombinations = combinations.ToString("N0"),
                TotalPermutations = permutations.ToString("N0"),
                CategoryBundleCount = categoryBundles.ToString("N0"),
                CategoryFormula = string.Join(" × ", itemsPerCategory),
                TooManyToList = tooMany,
                TopBundles = top
            };
        }
    }
}