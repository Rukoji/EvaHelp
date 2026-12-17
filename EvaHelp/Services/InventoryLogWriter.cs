
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public class InventoryLogWriter : IInventoryLogWriter
    {
        private readonly IInventoryLogStore _store;

        public InventoryLogWriter(IInventoryLogStore store)
        {
            _store = store;
        }

        public void RecordEdit(FoodItem item, string changes, string performedBy) =>
            _store.Add(new InventoryLogs
            {
                FoodItemId = item.Id,
                ItemName = item.ItemName,
                Action = "Edit",
                Changes = changes,
                PerformedBy = performedBy,
                TimestampUtc = DateTime.UtcNow
            });

        public void RecordDelete(FoodItem item, string performedBy) =>
            _store.Add(new InventoryLogs
            {
                FoodItemId = item.Id,
                ItemName = item.ItemName,
                Action = "Delete",
                Changes = $"Deleted ({item.Quantity} {item.Unit}, Category: {item.Category})",
                PerformedBy = performedBy,
                TimestampUtc = DateTime.UtcNow
            });
    }
}