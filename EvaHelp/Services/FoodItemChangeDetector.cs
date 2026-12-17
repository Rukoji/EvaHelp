
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public class FoodItemChangeDetector : IFoodItemChangeDetector
    {
        public string Describe(FoodItem before, FoodItem after)
        {
            var changes = new List<string>();

            if (before.ItemName != after.ItemName)
                changes.Add($"Name: '{before.ItemName}' → '{after.ItemName}'");

            if (before.Category != after.Category)
                changes.Add($"Category: '{before.Category}' → '{after.Category}'");

            if (before.Quantity != after.Quantity)
                changes.Add($"Quantity: {before.Quantity} → {after.Quantity}");

            if (before.Unit != after.Unit)
                changes.Add($"Unit: '{before.Unit}' → '{after.Unit}'");

            if (before.ExpirationDate != after.ExpirationDate)
                changes.Add($"Expiration: {before.ExpirationDate:MMM dd, yyyy} → {after.ExpirationDate:MMM dd, yyyy}");

            if (before.StorageLocation != after.StorageLocation)
                changes.Add($"Location: '{before.StorageLocation ?? "None"}' → '{after.StorageLocation ?? "None"}'");

            return changes.Any() ? string.Join(" | ", changes) : "No field values changed";
        }
    }
}