
using EvaHelp.Data;
using EvaHelp.Models;
using Microsoft.EntityFrameworkCore;
namespace EvaHelp.Services
{
    public class InventoryLogRepository : IInventoryLogReader, IInventoryLogStore
    {
        private readonly AppDbContext _context;

        public InventoryLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(InventoryLogs log) => _context.InventoryLogs.Add(log);

        public Task<List<InventoryLogs>> GetNewestFirstAsync() =>
            _context.InventoryLogs
                .AsNoTracking()
                .OrderByDescending(l => l.TimestampUtc)
                .ToListAsync();
    }
}