using System.ComponentModel.DataAnnotations;
using System.Numerics;
using EvaHelp.Models;

namespace EvaHelp.ViewModels
{
    public class BundlePlanRequest
    {
        [Range(1, 10, ErrorMessage = "Items per bundle must be between 1 and 10.")]
        public int ItemsPerBundle { get; set; } = 3;

        [Range(1, 1_000_000, ErrorMessage = "Enter the number of families to serve.")]
        public int FamiliesToServe { get; set; } = 100;
    }

    public class SuggestedBundle
    {
        public IReadOnlyList<FoodItem> Items { get; init; } = new List<FoodItem>();
        public int BundlesPossible { get; init; }
        public double CoveragePercent { get; init; }
        public bool UsesExpiringSoon { get; init; }
    }

    public class BundlePlanResult
    {
        public int AvailableItemTypes { get; init; }
        public BigInteger TotalCombinations { get; init; }
        public BigInteger TotalPermutations { get; init; }
        public BigInteger CategoryBundleCount { get; init; }
        public IReadOnlyList<int> ItemsPerCategory { get; init; } = new List<int>();
        public bool TooManyToList { get; init; }
        public IReadOnlyList<SuggestedBundle> TopBundles { get; init; } = new List<SuggestedBundle>();
    }

    public class BundlePlannerViewModel
    {
        public BundlePlanRequest Request { get; set; } = new();
        public BundlePlanResult? Result { get; set; }
    }
}