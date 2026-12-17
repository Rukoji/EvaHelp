
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IInventoryLogStore
    {
        void Add(InventoryLogs log);
    }
}