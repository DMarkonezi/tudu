namespace api.Repositories
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;

    using api.Models;
    using Api.Data;

    public class TaskRepository : Repository<TaskItem>, ITaskRepository
    {
        public TaskRepository(TuduDbContext context) : base(context) { }

        public async Task<IEnumerable<TaskItem>> GetBySubjectAsync(int subjectId)
        {
            return await _dbSet
                .Where(t => t.SubjectId == subjectId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Where(t => t.Status.ToString() == status)
                .ToListAsync();
        }
    }
}