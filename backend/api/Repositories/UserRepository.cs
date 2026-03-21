using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using api.Models;
    using Api.Data;

namespace api.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(TuduDbContext context) : base(context) { }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}