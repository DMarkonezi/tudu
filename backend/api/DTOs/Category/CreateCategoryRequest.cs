namespace api.DTOs.Category
{
    public class CreateCategoryRequest
    {
        public string? Name { get; set; }
        public string? Color { get; set; }
        public int? UserId { get; set; }
    }
}