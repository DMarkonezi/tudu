using System.Threading.Tasks;
using api.Models;


namespace api.Repositories
{
   
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
    }
}