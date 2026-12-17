// Services/CoverageFirstRanking.cs
using EvaHelp.ViewModels;
namespace EvaHelp.Services
{
    // Serve the most families first; ties go to bundles using expiring stock
    public class CoverageFirstRanking : IBundleRankingStrategy
    {
        public IEnumerable<SuggestedBundle> Rank(IEnumerable<SuggestedBundle> bundles) =>
            bundles
                .OrderByDescending(b => b.BundlesPossible)
                .ThenByDescending(b => b.UsesExpiringSoon)
                .ThenBy(b => b.Items.Min(i => i.ExpirationDate));
    }
}