namespace api.DTOs.Subject
{
    public class CreateSubjectRequest
    {
        public string? Name { get; set; }
        public int CategoryId { get; set; }
    }
}