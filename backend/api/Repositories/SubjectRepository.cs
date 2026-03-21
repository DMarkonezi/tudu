using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Models;
using Api.Data;

namespace api.Repositories
{
    public class SubjectRepository : Repository<Subject>, ISubjectRepository
    {
        public SubjectRepository(TuduDbContext context) : base(context) { }

        public async Task<IEnumerable<Subject>> GetByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(s => s.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<List<Subject>> GetByUserIdAsync(string userId)
        {
             return await _dbSet
                .Include(s => s.Category)
                .Where(s => s.Category.UserId == userId)
                .ToListAsync();
        }
    }
}