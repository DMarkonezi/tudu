namespace api.DTOs.Task
{
    using System;

    public class CreateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int SubjectId { get; set; }
        public DateTime Deadline { get; set; }
    }
}