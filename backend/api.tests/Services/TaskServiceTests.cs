using NUnit.Framework;
using Moq;
using api.Services;
using api.Repositories;
using api.Models;
using api.DTOs.Task;
using api.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Tests.Services
{
    public class TaskServiceTests
    {
        private Mock<ITaskRepository> _taskRepoMock;
        private Mock<ISubjectRepository> _subjectRepoMock;
        private TaskService _service;

        [SetUp]
        public void Setup()
        {
            _taskRepoMock = new Mock<ITaskRepository>();
            _subjectRepoMock = new Mock<ISubjectRepository>();
            _service = new TaskService(_taskRepoMock.Object, _subjectRepoMock.Object);
        }

        // 
        // Create Task tests
        // 

        [Test]
        public void CreateTask_ShouldThrow_WhenTitleMissing()
        {
            var request = new CreateTaskRequest 
            { 
                Title = "",
                SubjectId = 1,
                Deadline = DateTime.UtcNow.AddDays(1)
            };

            Assert.That(async () => await _service.CreateTaskAsync(request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Title is required"));
        }

        [Test]
        public void CreateTask_ShouldThrow_WhenSubjectIdIsZero()
        {
            var request = new CreateTaskRequest 
            { 
                Title = "Learn C#",
                SubjectId = 0, // Nevalidno
                Deadline = DateTime.UtcNow.AddDays(1)
            };

            Assert.That(async () => await _service.CreateTaskAsync(request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Subject ID must be greater than 0"));
        }

        [Test]
        public void CreateTask_ShouldThrow_WhenSubjectNotFound()
        {
            _subjectRepoMock.Setup(r => r.GetByIdAsync(1))
                            .ReturnsAsync((Subject?)null);

            var request = new CreateTaskRequest 
            { 
                Title = "Learn C#",
                SubjectId = 1,
                Deadline = DateTime.UtcNow.AddDays(1)
            };

            Assert.That(async () => await _service.CreateTaskAsync(request),
                        Throws.TypeOf<NotFoundException>()
                              .With.Message.EqualTo("Subject not found"));
        }

        [Test]
        public async Task CreateTask_ShouldCreateTask_WhenValidData()
        {
            var subject = new Subject { Id = 1, Name = "C#" };
            _subjectRepoMock.Setup(r => r.GetByIdAsync(1))
                            .ReturnsAsync(subject);

            _taskRepoMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
                         .Callback<TaskItem>(t => t.Id = 1)
                         .Returns(Task.CompletedTask);

            var deadline = DateTime.UtcNow.AddDays(1);
            var request = new CreateTaskRequest 
            { 
                Title = "Learn C#",
                Description = "Master async/await",
                SubjectId = 1,
                Deadline = deadline
            };

            var result = await _service.CreateTaskAsync(request);

            Assert.Multiple(() =>
            {
                Assert.That(result.Title, Is.EqualTo("Learn C#"));
                Assert.That(result.Description, Is.EqualTo("Master async/await"));
                Assert.That(result.SubjectId, Is.EqualTo(1));
                Assert.That(result.Status, Is.EqualTo("Pending"));
                Assert.That(result.Id, Is.GreaterThan(0));
                Assert.That(result.Deadline, Is.GreaterThan(DateTime.UtcNow));
            });
        }

        [Test]
        public async Task CreateTask_ShouldCallRepository_WhenValid()
        {
            var subject = new Subject { Id = 1, Name = "C#" };
            _subjectRepoMock.Setup(r => r.GetByIdAsync(1))
                            .ReturnsAsync(subject);

            _taskRepoMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
                         .Callback<TaskItem>(t => t.Id = 1)
                         .Returns(Task.CompletedTask);

            var request = new CreateTaskRequest 
            { 
                Title = "Learn C#",
                SubjectId = 1,
                Deadline = DateTime.UtcNow.AddDays(1)
            };

            await _service.CreateTaskAsync(request);

            _taskRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Once);
        }

        // 
        // Get Tasks tests
        // 

        [Test]
        public void GetTask_ShouldThrow_WhenNotFound()
        {
            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync((TaskItem?)null);

            Assert.That(async () => await _service.GetTaskAsync(1),
                        Throws.TypeOf<NotFoundException>()
                              .With.Message.EqualTo("Task not found"));
        }

        [Test]
        public async Task GetTask_ShouldReturnDto_WhenExists()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Learn C#",
                Description = "Master async/await",
                Status = Models.TaskStatus.Pending,
                Deadline = DateTime.UtcNow.AddDays(1),
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(task);

            var result = await _service.GetTaskAsync(1);

            Assert.Multiple(() =>
            {
                Assert.That(result.Id, Is.EqualTo(1));
                Assert.That(result.Title, Is.EqualTo("Learn C#"));
                Assert.That(result.Status, Is.EqualTo("Pending"));
            });
        }

        // 
        // Get Tasks by subject tests
        // 

        [Test]
        public async Task GetTasksBySubject_ShouldReturnEmptyList_WhenNoTasks()
        {
            _taskRepoMock.Setup(r => r.GetBySubjectAsync(1))
                         .ReturnsAsync(new List<TaskItem>());

            var results = await _service.GetTasksBySubjectAsync(1);

            Assert.That(results, Is.Empty);
        }

        [Test]
        public async Task GetTasksBySubject_ShouldReturnTasks_WhenTasksExist()
        {
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Task 1", Status = Models.TaskStatus.Pending, SubjectId = 1 },
                new TaskItem { Id = 2, Title = "Task 2", Status = Models.TaskStatus.Completed, SubjectId = 1 }
            };

            _taskRepoMock.Setup(r => r.GetBySubjectAsync(1))
                         .ReturnsAsync(tasks);

            var results = await _service.GetTasksBySubjectAsync(1);

            Assert.Multiple(() =>
            {
                var resultsList = results.ToList();  // Konvertuje se u List
                Assert.That(resultsList, Has.Count.EqualTo(2));
                Assert.That(results.Select(t => t.Title), Does.Contain("Task 1"));
                Assert.That(results.Select(t => t.Title), Does.Contain("Task 2"));
            });
        }

        // 
        // Get All Tasks test
        // 

        [Test]
        public async Task GetAllTasks_ShouldReturnEmptyList_WhenNoTasks()
        {
            _taskRepoMock.Setup(r => r.GetAllAsync())
                         .ReturnsAsync(new List<TaskItem>());

            var results = await _service.GetAllTasksAsync();

            Assert.That(results, Is.Empty);
        }

        [Test]
        public async Task GetAllTasks_ShouldReturnAllTasks()
        {
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Task 1", Status = Models.TaskStatus.Pending },
                new TaskItem { Id = 2, Title = "Task 2", Status = Models.TaskStatus.Completed },
                new TaskItem { Id = 3, Title = "Task 3", Status = Models.TaskStatus.Pending }
            };

            _taskRepoMock.Setup(r => r.GetAllAsync())
                         .ReturnsAsync(tasks);

            var results = await _service.GetAllTasksAsync();
            var resultsList = results.ToList();  // Konvertuje se u List
            Assert.That(resultsList, Has.Count.EqualTo(3));
        }

        // 
        // Update Task tests
        // 

        [Test]
        public void UpdateTask_ShouldThrow_WhenNotFound()
        {
            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync((TaskItem?)null);

            var request = new UpdateTaskRequest { Title = "Updated" };

            Assert.That(async () => await _service.UpdateTaskAsync(1, request),
                        Throws.TypeOf<NotFoundException>());
        }

        [Test]
        public void UpdateTask_ShouldThrow_WhenIdIsNegative()
        {
            var request = new UpdateTaskRequest { Title = "Updated" };

            Assert.That(async () => await _service.UpdateTaskAsync(-1, request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Invalid task ID"));
        }

        [Test]
        public void UpdateTask_ShouldThrow_WhenIdIsZero()
        {
            var request = new UpdateTaskRequest { Title = "Updated" };

            Assert.That(async () => await _service.UpdateTaskAsync(0, request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Invalid task ID"));
        }

        [Test]
        public async Task UpdateTask_ShouldUpdateTitle_WhenProvided()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Old Title",
                Status = Models.TaskStatus.Pending,
                Deadline = DateTime.UtcNow.AddDays(1),
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(task);

            _taskRepoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>()))
                         .Returns(Task.CompletedTask);

            var request = new UpdateTaskRequest { Title = "New Title" };
            var result = await _service.UpdateTaskAsync(1, request);

            Assert.That(result.Title, Is.EqualTo("New Title"));
        }

        [Test]
        public async Task UpdateTask_ShouldUpdateStatus_WhenProvided()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Task",
                Status = Models.TaskStatus.Pending,
                Deadline = DateTime.UtcNow.AddDays(1),
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(task);

            _taskRepoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>()))
                         .Returns(Task.CompletedTask);

            var request = new UpdateTaskRequest { Status = "Completed" };
            var result = await _service.UpdateTaskAsync(1, request);

            Assert.That(result.Status, Is.EqualTo("Completed"));
        }

        [Test]
        public void UpdateTask_ShouldThrow_WhenStatusInvalid()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Task",
                Status = Models.TaskStatus.Pending,
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(task);

            var request = new UpdateTaskRequest { Status = "InvalidStatus" };

            Assert.That(async () => await _service.UpdateTaskAsync(1, request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Invalid status"));
        }

        [Test]
        public async Task UpdateTask_ShouldCallRepository_WhenValid()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Task",
                Status = Models.TaskStatus.Pending,
                Deadline = DateTime.UtcNow.AddDays(1),
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(task);

            _taskRepoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>()))
                         .Returns(Task.CompletedTask);

            var request = new UpdateTaskRequest { Title = "Updated" };
            await _service.UpdateTaskAsync(1, request);

            _taskRepoMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
        }

        // 
        // Delete Task tests
        //

        [Test]
        public void DeleteTask_ShouldThrow_WhenNotFound()
        {
            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync((TaskItem?)null);

            Assert.That(async () => await _service.DeleteTaskAsync(1),
                        Throws.TypeOf<NotFoundException>());
        }

        [Test]
        public void DeleteTask_ShouldThrow_WhenIdIsNegative()
        {
            Assert.That(async () => await _service.DeleteTaskAsync(-1),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public void DeleteTask_ShouldThrow_WhenIdIsZero()
        {
            Assert.That(async () => await _service.DeleteTaskAsync(0),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public async Task DeleteTask_ShouldCallRepository_WhenValid()
        {
            _taskRepoMock.Setup(r => r.GetByIdAsync(1))
                         .ReturnsAsync(new TaskItem { Id = 1 });

            _taskRepoMock.Setup(r => r.DeleteAsync(1))
                         .Returns(Task.CompletedTask);

            await _service.DeleteTaskAsync(1);

            _taskRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Test]
        public void CreateTask_ShouldThrow_WhenDeadlineIsInPast()
        {
            var subject = new Subject { Id = 1, Name = "C#" };
            _subjectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(subject);

            var request = new CreateTaskRequest
            {
                Title = "Learn C#",
                SubjectId = 1,
                Deadline = DateTime.UtcNow.AddDays(-1) // Juce u odnosu na dan kreiranja
            };

            Assert.That(async () => await _service.CreateTaskAsync(request),
                        Throws.TypeOf<BadRequestException>()
                            .With.Message.EqualTo("Deadline must be in future"));
        }

        [Test]
        public void CreateTask_ShouldThrow_WhenDeadlineIsNow()
        {
            var subject = new Subject { Id = 1, Name = "C#" };
            _subjectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(subject);

            var request = new CreateTaskRequest
            {
                Title = "Learn C#",
                SubjectId = 1,
                Deadline = DateTime.UtcNow
            };

            Assert.That(async () => await _service.CreateTaskAsync(request),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public void UpdateTask_ShouldThrow_WhenDeadlineIsInPast()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Task",
                Status = Models.TaskStatus.Pending,
                Deadline = DateTime.UtcNow.AddDays(1),
                SubjectId = 1
            };

            _taskRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

            var request = new UpdateTaskRequest
            {
                Deadline = DateTime.UtcNow.AddDays(-1)
            };

            Assert.That(async () => await _service.UpdateTaskAsync(1, request),
                        Throws.TypeOf<BadRequestException>()
                            .With.Message.EqualTo("Deadline must be in future"));
        }
    }
}