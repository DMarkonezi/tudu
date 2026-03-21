using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    [Table("categories")]
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Color { get; set; }
        public string? UserId { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}