namespace api.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using api.DTOs.Task;
    using api.Services;

    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetById(int id)
        {
            var task = await _taskService.GetTaskAsync(id);
            return Ok(task);
        }

        [HttpGet("subject/{subjectId}")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetBySubject(int subjectId)
        {
            var tasks = await _taskService.GetTasksBySubjectAsync(subjectId);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> Create(CreateTaskRequest request)
        {
            var task = await _taskService.CreateTaskAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTaskRequest request)
        {
            await _taskService.UpdateTaskAsync(id, request);
            var updatedTask = await _taskService.GetTaskAsync(id);
            return Ok(updatedTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}