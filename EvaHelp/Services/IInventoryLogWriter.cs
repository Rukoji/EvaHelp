
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IInventoryLogWriter
    {
        void RecordEdit(FoodItem item, string changes, string performedBy);
        void RecordDelete(FoodItem item, string performedBy);
    }
}