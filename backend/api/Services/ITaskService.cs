namespace api.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using api.DTOs.Task;

    public interface ITaskService
    {
        Task<TaskDto> GetTaskAsync(int id);
        Task<IEnumerable<TaskDto>> GetTasksBySubjectAsync(int subjectId);
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto> CreateTaskAsync(CreateTaskRequest request);
        Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskRequest request);
        Task DeleteTaskAsync(int id);
    }
}