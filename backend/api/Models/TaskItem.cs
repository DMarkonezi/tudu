using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public enum TaskStatus
    {
        Completed,
        Pending,
        Upcoming,
        Overdue
    }

    [Table("tasks")]
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskStatus? Status { get; set; }
        public DateTime Deadline { get; set; }

        // Foreign Keys
        public int SubjectId { get; set; }

        // Navigation properties
        public Subject? Subject { get; set; }
    }
}