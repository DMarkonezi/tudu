using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;

namespace api.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetWithSubjectsAsync();

        Task<bool> ExistsByNameAsync(string name, string userId);

        Task<List<Category>> GetByUserIdAsync(string userId);
    }
}