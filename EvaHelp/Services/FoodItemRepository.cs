using EvaHelp.Data;
using EvaHelp.Models;
using Microsoft.EntityFrameworkCore;

namespace EvaHelp.Services
{
    public class FoodItemRepository : IFoodItemRepository
    {
        private readonly AppDbContext _context;

        public FoodItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<FoodItem>> GetAllAsync() =>
            _context.FoodItems
                .AsNoTracking()
                .OrderBy(f => f.ExpirationDate)
                .ToListAsync();
    }
}