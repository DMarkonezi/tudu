using NUnit.Framework;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FrontendTests.API;

[TestFixture]
internal class UserFlowApiTests
{
    private IPlaywright _playwright;
    private IAPIRequestContext _request;
    private string _baseUrl = "http://localhost:5106";
    private int _userId;
    private int _categoryId;
    private int _subjectId;

    [SetUp]
    public async Task SetupAPITesting()
    {
        var headers = new Dictionary<string, string>
        {
            { "Accept", "application/json" },
            { "Content-Type", "application/json" }
        };

        _playwright = await Playwright.CreateAsync();
        _request = await _playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = _baseUrl,
            ExtraHTTPHeaders = headers,
            IgnoreHTTPSErrors = true
        });

        await RegisterTestUser();
    }

    private async Task RegisterTestUser()
    {
        var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);

        await using var response = await _request.PostAsync("/api/auth/register", new APIRequestContextOptions()
        {
            DataObject = new
            {
                firstName = "Test",
                lastName = "User",
                username = $"testuser_{uniqueId}",
                email = $"test_{uniqueId}@example.com",
                password = "TestPassword123!"
            }
        });

        if (response.Status != 200 && response.Status != 201)
            Assert.Fail($"Registration failed: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.TryGetProperty("id", out var idProperty) ?? false)
            _userId = idProperty.GetInt32();
        else
            Assert.Fail("Could not extract user ID from registration response");

        if (_userId <= 0)
            Assert.Fail("Registration returned invalid user ID");
    }

    // ==================== CATEGORY TESTS ====================

    [Test]
    public async Task CreateCategory_ValidData_ReturnsSuccess()
    {
        await using var response = await _request.PostAsync("/api/categories", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "University",
                color = "#FF5733",
                userId = _userId
            }
        });

        if (response.Status != 201 && response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        if (!(jsonResult?.TryGetProperty("id", out var idProperty) ?? false))
            Assert.Fail("Could not extract category ID from response");

        Assert.Multiple(() =>
        {
            Assert.That(jsonResult?.GetProperty("name").GetString(), Is.EqualTo("University"));
            Assert.That(jsonResult?.GetProperty("color").GetString(), Is.EqualTo("#FF5733"));
        });
    }

    [Test]
    public async Task CreateCategory_MissingName_ReturnsBadRequest()
    {
        await using var response = await _request.PostAsync("/api/categories", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "",
                color = "#FF5733",
                userId = _userId
            }
        });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test]
    public async Task GetCategory_WithValidId_ReturnsCategory()
    {
        await CreateTestCategory();

        await using var response = await _request.GetAsync($"/api/categories/{_categoryId}");

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        Assert.Multiple(() =>
        {
            Assert.That(jsonResult?.GetProperty("id").GetInt32(), Is.EqualTo(_categoryId));
            Assert.That(jsonResult?.GetProperty("name").GetString(), Is.EqualTo("Test Category"));
        });
    }

    [Test]
    public async Task GetCategory_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.GetAsync("/api/categories/999999");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task UpdateCategory_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.PutAsync("/api/categories/999999", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "Updated",
                color = "#00FF00"
            }
        });

        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task DeleteCategory_ValidId_ReturnsSuccess()
    {
        await CreateTestCategory();

        await using var response = await _request.DeleteAsync($"/api/categories/{_categoryId}");

        Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(204));
    }

    [Test]
    public async Task DeleteCategory_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.DeleteAsync("/api/categories/999999");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    //
    // Subject Tests
    //
    [Test]
    public async Task CreateSubject_ValidData_ReturnsSuccess()
    {
        await CreateTestCategory();

        await using var response = await _request.PostAsync("/api/subjects", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "Mathematics",
                categoryId = _categoryId,
                userId = _userId
            }
        });

        if (response.Status != 201 && response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        if (!(jsonResult?.TryGetProperty("id", out var idProperty) ?? false))
            Assert.Fail("Could not extract subject ID from response");

        Assert.That(jsonResult?.GetProperty("name").GetString(), Is.EqualTo("Mathematics"));
    }

    [Test]
    public async Task CreateSubject_MissingName_ReturnsBadRequest()
    {
        await CreateTestCategory();

        await using var response = await _request.PostAsync("/api/subjects", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "",
                categoryId = _categoryId,
                userId = _userId
            }
        });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test]
    public async Task GetSubject_WithValidId_ReturnsSubject()
    {
        await CreateTestCategory();
        await CreateTestSubject();

        await using var response = await _request.GetAsync($"/api/subjects/{_subjectId}");

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        Assert.Multiple(() =>
        {
            Assert.That(jsonResult?.GetProperty("id").GetInt32(), Is.EqualTo(_subjectId));
            Assert.That(jsonResult?.GetProperty("name").GetString(), Is.EqualTo("Test Subject"));
        });
    }

    [Test]
    public async Task GetSubject_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.GetAsync("/api/subjects/999999");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task GetSubjectsByCategory_WithValidCategoryId_ReturnsListOfSubjects()
    {
        await CreateTestCategory();
        await CreateTestSubject();

        await using var response = await _request.GetAsync($"/api/subjects/category/{_categoryId}");

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.ValueKind != System.Text.Json.JsonValueKind.Array)
            Assert.Fail("Response is not a valid array");

        Assert.That(jsonResult?.GetArrayLength(), Is.GreaterThanOrEqualTo(1));
    }

    //
    // Task Tests
    //

    [Test]
    public async Task CreateTask_ValidData_ReturnsSuccess()
    {
        await CreateTestCategory();
        await CreateTestSubject();

        var deadline = DateTime.UtcNow.AddDays(7).ToString("O");

        await using var response = await _request.PostAsync("/api/tasks", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "Complete Math Homework",
                description = "Do exercises from chapter 5",
                subjectId = _subjectId,
                userId = _userId,
                deadline = deadline,
                status = "Pending"
            }
        });

        if (response.Status != 201 && response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        Assert.Multiple(() =>
        {
            Assert.That(jsonResult?.GetProperty("title").GetString(), Is.EqualTo("Complete Math Homework"));
            Assert.That(jsonResult?.GetProperty("description").GetString(), Is.EqualTo("Do exercises from chapter 5"));
        });
    }

    [Test]
    public async Task CreateTask_MissingTitle_ReturnsBadRequest()
    {
        await CreateTestCategory();
        await CreateTestSubject();

        var deadline = DateTime.UtcNow.AddDays(7).ToString("O");

        await using var response = await _request.PostAsync("/api/tasks", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "",
                subjectId = _subjectId,
                userId = _userId,
                deadline = deadline
            }
        });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test]
    public async Task CreateTask_DeadlineInPast_ReturnsBadRequest()
    {
        await CreateTestCategory();
        await CreateTestSubject();

        var deadline = DateTime.UtcNow.AddDays(-1).ToString("O");

        await using var response = await _request.PostAsync("/api/tasks", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "Test Task",
                subjectId = _subjectId,
                userId = _userId,
                deadline = deadline
            }
        });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test]
    public async Task GetTask_WithValidId_ReturnsTask()
    {
        await CreateTestCategory();
        await CreateTestSubject();
        int taskId = await CreateTestTask();

        await using var response = await _request.GetAsync($"/api/tasks/{taskId}");

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        Assert.Multiple(() =>
        {
            Assert.That(jsonResult?.GetProperty("id").GetInt32(), Is.EqualTo(taskId));
            Assert.That(jsonResult?.GetProperty("title").GetString(), Is.EqualTo("Test Task"));
        });
    }

    [Test]
    public async Task GetTask_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.GetAsync("/api/tasks/999999");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task UpdateTask_ValidData_ReturnsSuccess()
    {
        await CreateTestCategory();
        await CreateTestSubject();
        int taskId = await CreateTestTask();

        await using var response = await _request.PutAsync($"/api/tasks/{taskId}", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "Updated Task Title",
                description = "Updated description",
                status = "Completed"
            }
        });

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        Assert.That(jsonResult?.GetProperty("title").GetString(), Is.EqualTo("Updated Task Title"));
    }

    [Test]
    public async Task UpdateTask_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.PutAsync("/api/tasks/999999", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "Updated",
                status = "Completed"
            }
        });

        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task UpdateTask_WithInvalidStatus_ReturnsBadRequest()
    {
        await CreateTestCategory();
        await CreateTestSubject();
        int taskId = await CreateTestTask();

        await using var response = await _request.PutAsync($"/api/tasks/{taskId}", new APIRequestContextOptions()
        {
            DataObject = new
            {
                status = "InvalidStatus"
            }
        });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test]
    public async Task DeleteTask_ValidId_ReturnsSuccess()
    {
        await CreateTestCategory();
        await CreateTestSubject();
        int taskId = await CreateTestTask();

        await using var response = await _request.DeleteAsync($"/api/tasks/{taskId}");

        Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(204));
    }

    [Test]
    public async Task DeleteTask_WithInvalidId_ReturnsNotFound()
    {
        await using var response = await _request.DeleteAsync("/api/tasks/999999");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task GetTasksBySubject_WithValidSubjectId_ReturnsListOfTasks()
    {
        await CreateTestCategory();
        await CreateTestSubject();
        await CreateTestTask();

        await using var response = await _request.GetAsync($"/api/tasks/subject/{_subjectId}");

        if (response.Status != 200)
            Assert.Fail($"Code: {response.Status} - {response.StatusText}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.ValueKind != System.Text.Json.JsonValueKind.Array)
            Assert.Fail("Response is not a valid array");

        Assert.That(jsonResult?.GetArrayLength(), Is.GreaterThanOrEqualTo(1));
    }

    // Helper metode

    private async Task CreateTestCategory()
    {
        await using var response = await _request.PostAsync("/api/categories", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "Test Category",
                color = "#FF5733",
                userId = _userId
            }
        });

        if (response.Status != 200 && response.Status != 201)
            Assert.Fail($"CreateTestCategory failed: {response.Status}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.TryGetProperty("id", out var idProperty) ?? false)
            _categoryId = idProperty.GetInt32();
        else
            Assert.Fail("Could not extract category ID from helper response");
    }

    private async Task CreateTestSubject()
    {
        await using var response = await _request.PostAsync("/api/subjects", new APIRequestContextOptions()
        {
            DataObject = new
            {
                name = "Test Subject",
                categoryId = _categoryId,
                userId = _userId
            }
        });

        if (response.Status != 200 && response.Status != 201)
            Assert.Fail($"CreateTestSubject failed: {response.Status}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.TryGetProperty("id", out var idProperty) ?? false)
            _subjectId = idProperty.GetInt32();
        else
            Assert.Fail("Could not extract subject ID from helper response");
    }

    private async Task<int> CreateTestTask()
    {
        var deadline = DateTime.UtcNow.AddDays(7).ToString("O");

        await using var response = await _request.PostAsync("/api/tasks", new APIRequestContextOptions()
        {
            DataObject = new
            {
                title = "Test Task",
                description = "Test Description",
                subjectId = _subjectId,
                userId = _userId,
                deadline = deadline,
                status = "Pending"
            }
        });

        if (response.Status != 200 && response.Status != 201)
            Assert.Fail($"CreateTestTask failed: {response.Status}");

        var jsonResult = await response.JsonAsync();
        if (jsonResult?.TryGetProperty("id", out var idProperty) ?? false)
            return idProperty.GetInt32();

        Assert.Fail("Could not extract task ID from helper response");
        return 0;
    }

    [TearDown]
    public async Task TearDownAPITesting()
    {
        if (_request != null)
            await _request.DisposeAsync();
        if (_playwright != null)
            _playwright.Dispose();
    }
}