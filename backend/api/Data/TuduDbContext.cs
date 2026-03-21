using api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class TuduDbContext : DbContext
    {
        public TuduDbContext(DbContextOptions<TuduDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
    }
}