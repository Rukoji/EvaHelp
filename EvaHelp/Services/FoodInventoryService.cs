// Services/FoodInventoryService.cs
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public class FoodInventoryService : IFoodInventoryService
    {
        private readonly IFoodItemRepository _items;
        private readonly IFoodItemChangeDetector _changeDetector;
        private readonly IInventoryLogWriter _logWriter;
        private readonly IUnitOfWork _unitOfWork;

        public FoodInventoryService(
            IFoodItemRepository items,
            IFoodItemChangeDetector changeDetector,
            IInventoryLogWriter logWriter,
            IUnitOfWork unitOfWork)
        {
            _items = items;
            _changeDetector = changeDetector;
            _logWriter = logWriter;
            _unitOfWork = unitOfWork;
        }

        public Task<List<FoodItem>> GetAllAsync() => _items.GetAllAsync();

        public async Task CreateAsync(FoodItem item)
        {
            await _items.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> EditAsync(FoodItem updated, string performedBy)
        {
            var existing = await _items.FindAsync(updated.Id);
            if (existing == null) return false;

            var changes = _changeDetector.Describe(existing, updated);

            existing.ItemName = updated.ItemName;
            existing.Category = updated.Category;
            existing.Quantity = updated.Quantity;
            existing.Unit = updated.Unit;
            existing.ExpirationDate = updated.ExpirationDate;
            existing.StorageLocation = updated.StorageLocation;

            _logWriter.RecordEdit(existing, changes, performedBy);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id, string performedBy)
        {
            var item = await _items.FindAsync(id);
            if (item == null) return false;

            _logWriter.RecordDelete(item, performedBy);
            _items.Remove(item);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
