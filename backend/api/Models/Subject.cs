using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    [Table("subjects")]
    public class Subject
    {
        public int Id { get; set; }
        public string? Name {get; set;}

        // Foreign Keys
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<TaskItem> Tasks { get; set; } = [];
    }
}