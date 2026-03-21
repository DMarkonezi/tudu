using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    [Table("users")]
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }  
        public string? Email { get; set; }
        public string? Password { get; set; }
        
        // Navigation properties
        public ICollection<Category> Categories { get; set; } = [];
        public ICollection<Subject> Subjects { get; set; } = [];
        public ICollection<TaskItem> Tasks { get; set; } = [];
    }
}