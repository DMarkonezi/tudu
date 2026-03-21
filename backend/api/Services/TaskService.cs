namespace api.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using api.DTOs.Task;
    using api.Exceptions;
    using api.Models;
    using api.Repositories;
    using TaskStatus = Models.TaskStatus;

    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ISubjectRepository _subjectRepository;

        public TaskService(
            ITaskRepository taskRepository,
            ISubjectRepository subjectRepository)
        {
            _taskRepository = taskRepository;
            _subjectRepository = subjectRepository;
        }

        public async Task<TaskDto> GetTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new NotFoundException("Task not found");
            return MapToDto(task);
        }

        public async Task<IEnumerable<TaskDto>> GetTasksBySubjectAsync(int subjectId)
        {
            var tasks = await _taskRepository.GetBySubjectAsync(subjectId);
            return tasks.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return tasks.Select(MapToDto).ToList();
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new BadRequestException("Title is required");

            if (request.SubjectId <= 0)
                throw new BadRequestException("Subject ID must be greater than 0");

            if (request.Deadline < DateTime.UtcNow) 
                throw new BadRequestException("Deadline must be in future");

            var subject = await _subjectRepository.GetByIdAsync(request.SubjectId);
            if (subject == null)
                throw new NotFoundException("Subject not found");

            // Kreiraj task
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Status = TaskStatus.Pending,
                Deadline = DateTime.SpecifyKind(request.Deadline, DateTimeKind.Utc), 
                SubjectId = request.SubjectId
            };

            await _taskRepository.AddAsync(task);
            return MapToDto(task);
        }

        public async Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskRequest request)
        {
            if (id <= 0)
                throw new BadRequestException("Invalid task ID");

            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new NotFoundException("Task not found");

            if (!string.IsNullOrEmpty(request.Title))
                task.Title = request.Title;

            if (!string.IsNullOrEmpty(request.Description))
                task.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Status))
            {
                if (Enum.TryParse<TaskStatus>(request.Status, out var status))
                    task.Status = status;
                else
                    throw new BadRequestException("Invalid status");
            }

            if (request.Deadline.HasValue)
            {
                if (request.Deadline.Value < DateTime.UtcNow)
                    throw new BadRequestException("Deadline must be in future");
                
                task.Deadline = request.Deadline.Value.ToUniversalTime();
            }

            await _taskRepository.UpdateAsync(task);
            
            return MapToDto(task);
        }

        public async Task DeleteTaskAsync(int id)
        {
            if (id <= 0)
                throw new BadRequestException("Invalid task ID");

            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new NotFoundException("Task not found");

            await _taskRepository.DeleteAsync(id);
        }

        private TaskDto MapToDto(TaskItem task)
        {
            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.ToString(),
                Deadline = task.Deadline,
                SubjectId = task.SubjectId
            };
        }
    }
}