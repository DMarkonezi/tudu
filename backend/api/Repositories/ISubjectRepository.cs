using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;

namespace api.Repositories
{
    public interface ISubjectRepository : IRepository<Subject>
    {
        Task<IEnumerable<Subject>> GetByCategoryAsync(int categoryId);

        Task<List<Subject>> GetByUserIdAsync(string userId);
    }
}