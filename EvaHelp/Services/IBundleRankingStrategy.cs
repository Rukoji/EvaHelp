
using EvaHelp.ViewModels;
namespace EvaHelp.Services
{
    public interface IBundleRankingStrategy
    {
        IEnumerable<SuggestedBundle> Rank(IEnumerable<SuggestedBundle> bundles);
    }
}