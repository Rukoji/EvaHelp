
using EvaHelp.Models;
namespace EvaHelp.Services
{
    public interface IInventoryLogReader
    {
        Task<List<InventoryLogs>> GetNewestFirstAsync();
    }
}