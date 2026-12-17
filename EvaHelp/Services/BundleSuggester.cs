
using EvaHelp.Models;
using EvaHelp.ViewModels;
namespace EvaHelp.Services
{
    public class BundleSuggester : IBundleSuggester
    {
        private const int TopCount = 5;

        private readonly ICombinationEnumerator _enumerator;
        private readonly IBundleRankingStrategy _ranking;

        public BundleSuggester(ICombinationEnumerator enumerator, IBundleRankingStrategy ranking)
        {
            _enumerator = enumerator;
            _ranking = ranking;
        }

        public IReadOnlyList<SuggestedBundle> Suggest(IReadOnlyList<FoodItem> available, int itemsPerBundle, int familiesToServe)
        {
            var candidates = _enumerator
                .Enumerate(available.Count, itemsPerBundle)
                .Select(indexes => BuildBundle(indexes.Select(i => available[i]).ToList(), familiesToServe));

            return _ranking.Rank(candidates).Take(TopCount).ToList();
        }

        private static SuggestedBundle BuildBundle(List<FoodItem> items, int familiesToServe)
        {
            int bundles = items.Min(i => i.Quantity); // 1 unit of each item per bundle

            return new SuggestedBundle
            {
                Items = items,
                BundlesPossible = bundles,
                CoveragePercent = Math.Min(100.0, 100.0 * bundles / familiesToServe),
                UsesExpiringSoon = items.Any(i => i.IsExpiringSoon())
            };
        }
    }
}