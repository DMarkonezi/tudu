using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Models;
using Api.Data;

namespace api.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(TuduDbContext context) : base(context) { }

        public async Task<bool> ExistsByNameAsync(string name, string userId)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(userId))
                return false;

            var normalized = name.Trim().ToLower();

            return await _dbSet.AnyAsync(c =>
                c.UserId == userId &&
                c.Name != null &&
                c.Name.ToLower() == normalized);
        }

        public async Task<List<Category>> GetByUserIdAsync(string userId)
        {
            return await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetWithSubjectsAsync()
        {
            return await _dbSet
                .Include(c => c.Subjects)
                .ToListAsync();
        }
    }
}