using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;


namespace api.Repositories
{
   
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetBySubjectAsync(int subjectId);
        Task<IEnumerable<TaskItem>> GetByStatusAsync(string status);
    }
}