namespace FrontendTests.E2E;
using NUnit.Framework;
using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using Microsoft.Playwright.NUnit;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class TuduAppE2ETests : PageTest
{   
    private IPage page;
    private IBrowser browser;
    private string _baseUrl = "http://localhost:3000";
    private string _testEmail;
    private string _testUsername;
    private string _testPassword = "TestPassword123!";

    [SetUp]
    public async Task Setup()
    {
        _testUsername = $"testuser_{Guid.NewGuid().ToString()[..6]}";
        _testEmail = $"test_{Guid.NewGuid().ToString()[..6]}@example.com";

        browser = await Playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            SlowMo = 500
        });

        page = await browser.NewPageAsync(new()
        {
            ViewportSize = new()
            {
                Width = 1280,
                Height = 720
            },
            ScreenSize = new()
            {
                Width = 1280,
                Height = 720
            },
            RecordVideoDir = "../../../Videos"
        });
    }

    // Auth

    [Test]
    public async Task RegisterUser_ValidData_SuccessfullyCreatesAccount()
    {
        await page.GotoAsync($"{_baseUrl}/register");

        // Popuni se forma za registraciju
        await page.Locator("#firstName").FillAsync("Test");
        await page.Locator("#lastName").FillAsync("User");
        await page.Locator("#email").FillAsync(_testEmail);
        await page.Locator("#username").FillAsync(_testUsername);
        await page.Locator("#password").FillAsync(_testPassword);

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/01_Register_Form.png" });

        // Button reg je kliknut
        await page.Locator("#registerForm").Locator("button[type='submit']").ClickAsync();

        // Ucitava se dashboard
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/02_Register_Success.png" });

        // I proverava da li je ucitan dashboard
        await Expect(page.Locator("text=Categories")).ToBeVisibleAsync();
    }

    [Test]
    public async Task LoginUser_ValidCredentials_SuccessfullyLogsIn()
    {
        // Prvo registruj korisnika
        await RegisterNewUser();

        await page.GotoAsync($"{_baseUrl}");

        // Popuni login formu
        await page.Locator("#username").FillAsync(_testUsername);
        await page.Locator("#password").FillAsync(_testPassword);

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/03_Login_Form.png" });

        // Klikni Login
        await page.Locator("#loginForm").Locator("button[type='submit']").ClickAsync();

        // Ceka se dashboard
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/04_Login_Success.png" });

        // I proverava da li je ucitan dashboard
        await Expect(page.Locator("text=Categories")).ToBeVisibleAsync();
    }

    //
    // Category Tests
    //

    [Test]
    public async Task CreateCategory_ValidData_SuccessfullyCreatesCategory()
    {
        await RegisterAndLogin();

        await page.Locator("#addCategoryBtn").ClickAsync();

        var addCategoryBtn = page.Locator("#addCategoryBtn");
        await Expect(addCategoryBtn).ToBeVisibleAsync();

        await page.Locator("#categoryName").FillAsync("University");
        await page.Locator("#categoryColor").FillAsync("#3498db");

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/05_Add_Category.png" });

        // Submit formu
        await page.Locator("#categoryForm").Locator("button[type='submit']").ClickAsync();

        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/06_Category_Created.png" });

        // Proverava da li je vidljiv
        await Expect(page.Locator("text=University")).ToBeVisibleAsync();
    }

    [Test]
    public async Task AddSubjectToCategory_ValidData_SuccessfullyCreatesSubject()
    {
        await RegisterAndLogin();
        await CreateCategory("University", "#3498db");

        var categoryElement = page.Locator(".categories-list").Locator("text=University");
        await categoryElement.First.ClickAsync();
        await page.WaitForTimeoutAsync(500);

        var addSubjectButton = page.Locator("button[title='Add subject']");
        Assert.That(await addSubjectButton.CountAsync(), Is.GreaterThan(0), "Add Subject button not found");
        await addSubjectButton.First.ClickAsync();

        var subjectModal = page.Locator("#subjectModal");
        await subjectModal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        await page.Locator("#subjectName").FillAsync("Mathematics");

        await page.Locator("#subjectForm button[type='submit']").ClickAsync();

        await page.WaitForTimeoutAsync(500);
        await Expect(page.Locator("text=Mathematics")).ToBeVisibleAsync();

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/08_Subject_Created.png" });
    }

    // [Test]
    // public async Task CompleteFullWorkflow_RegisterLoginCreateAndManageTasks()
    // {
    //     await page.GotoAsync($"{_baseUrl}/register");

    //     await page.Locator("#firstName").FillAsync("John");
    //     await page.Locator("#lastName").FillAsync("Doe");

    //     var uniqueEmail = $"john_{Guid.NewGuid().ToString()[..4]}@example.com";
    //     var uniqueUsername = $"johndoe_{Guid.NewGuid().ToString()[..4]}";

    //     await page.Locator("#email").FillAsync(uniqueEmail);
    //     await page.Locator("#username").FillAsync(uniqueUsername);
    //     await page.Locator("#password").FillAsync("SecurePass123!");

    //     await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_01_Register.png" });

    //     await page.Locator("#registerForm button[type='submit']").ClickAsync();

    //     // čekaj da se dashboard učita
    //     await Expect(page.Locator("#addCategoryBtn")).ToBeVisibleAsync();

    //     await page.Locator("#addCategoryBtn").ClickAsync();

    //     await page.Locator("#categoryModal").WaitForAsync(new()
    //     {
    //         State = WaitForSelectorState.Visible
    //     });

    //     await page.Locator("#categoryName").FillAsync("Personal");
    //     await page.Locator("#categoryColor").FillAsync("#9b59b6");

    //     await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_02_Category.png" });

    //     await page.Locator("#categoryForm button[type='submit']").ClickAsync();

    //     var category = page.Locator("text=Personal");
    //     await Expect(category).ToBeVisibleAsync();

    //     await category.First.ClickAsync();

    //     await page.WaitForTimeoutAsync(400);


    //     var addSubjectBtn = page.Locator("#addSubjectBtn");

    //     if (await addSubjectBtn.CountAsync() == 0)
    //         addSubjectBtn = page.Locator("button[title='Add subject']");

    //     await Expect(addSubjectBtn).ToBeVisibleAsync();
    //     await addSubjectBtn.First.ClickAsync();

    //     await page.Locator("#subjectModal").WaitForAsync(new()
    //     {
    //         State = WaitForSelectorState.Visible
    //     });

    //     await page.Locator("#subjectName").FillAsync("Shopping");

    //     await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_03_Subject.png" });

    //     await page.Locator("#subjectForm button[type='submit']").ClickAsync();

    //     var subject = page.Locator("text=Shopping");
    //     await Expect(subject).ToBeVisibleAsync();

    //     // klikni subject da otvori tasks panel
    //     await subject.First.ClickAsync();
    //     await page.WaitForTimeoutAsync(400);

    //     var addTaskBtn = page.Locator("#addTaskBtn");

    //     if (await addTaskBtn.CountAsync() == 0)
    //         addTaskBtn = page.Locator("button:has-text('Add Task')");

    //     await Expect(addTaskBtn).ToBeVisibleAsync();
    //     await addTaskBtn.First.ClickAsync();

    //     await page.Locator("#taskModal").WaitForAsync(new()
    //     {
    //         State = WaitForSelectorState.Visible
    //     });

    //     var tomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm");

    //     await page.Locator("#taskTitle").FillAsync("Buy groceries");
    //     await page.Locator("#taskDescription").FillAsync("Milk, eggs, bread");
    //     await page.Locator("#taskDeadline").FillAsync(tomorrow);

    //     await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_04_Task.png" });

    //     await page.Locator("#taskForm button[type='submit']").ClickAsync();

    //     var task = page.Locator("text=Buy groceries");
    //     await Expect(task).ToBeVisibleAsync();

    //     await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_Final.png" });

    //     await Expect(page.Locator("text=Personal")).ToBeVisibleAsync();
    //     await Expect(page.Locator("text=Shopping")).ToBeVisibleAsync();
    //     await Expect(page.Locator("text=Buy groceries")).ToBeVisibleAsync();
    // }

    [Test]
    public async Task CompleteFullWorkflow_RegisterLoginCreateAndManageTasks()
    {
        await page.GotoAsync($"{_baseUrl}/register");

        await page.Locator("#firstName").FillAsync("John");
        await page.Locator("#lastName").FillAsync("Doe");

        var uniqueEmail = $"john_{Guid.NewGuid().ToString()[..4]}@example.com";
        var uniqueUsername = $"johndoe_{Guid.NewGuid().ToString()[..4]}";

        await page.Locator("#email").FillAsync(uniqueEmail);
        await page.Locator("#username").FillAsync(uniqueUsername);
        await page.Locator("#password").FillAsync("SecurePass123!");

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_01_Register.png" });

        await page.Locator("#registerForm button[type='submit']").ClickAsync();
        await Expect(page.Locator("#addCategoryBtn")).ToBeVisibleAsync();

        // Kreiraj kategoriju
        await page.Locator("#addCategoryBtn").ClickAsync();
        await page.Locator("#categoryModal").WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await page.Locator("#categoryName").FillAsync("Personal");
        await page.Locator("#categoryColor").FillAsync("#9b59b6");
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_02_Category.png" });
        await page.Locator("#categoryForm button[type='submit']").ClickAsync();
        await Expect(page.Locator("text=Personal")).ToBeVisibleAsync();

        // Otvori kategoriju i kreiraj subject
        await page.Locator(".categories-list").Locator("text=Personal").First.ClickAsync();
        await page.WaitForTimeoutAsync(400);

        var addSubjectBtn = page.Locator("button[title='Add subject']");
        await Expect(addSubjectBtn.First).ToBeVisibleAsync();
        await addSubjectBtn.First.ClickAsync();

        await page.Locator("#subjectModal").WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await page.Locator("#subjectName").FillAsync("Shopping");
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_03_Subject.png" });
        await page.Locator("#subjectForm button[type='submit']").ClickAsync();
        await Expect(page.Locator("text=Shopping")).ToBeVisibleAsync();

        // Otvori subject i kreiraj task
        await page.Locator(".categories-list").Locator("text=Shopping").First.ClickAsync();
        await page.Locator("#addTaskBtn").WaitForAsync(new() 
        { 
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        await page.Locator("#addTaskBtn").ClickAsync();
        await page.Locator("#taskModal").WaitForAsync(new() { State = WaitForSelectorState.Visible });

        var tomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm");
        await page.Locator("#taskTitle").FillAsync("Buy groceries");
        await page.Locator("#taskDescription").FillAsync("Milk, eggs, bread");
        await page.Locator("#taskDeadline").FillAsync(tomorrow);
        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_04_Task.png" });
        await page.Locator("#taskForm button[type='submit']").ClickAsync();

        await page.ScreenshotAsync(new() { Path = "../../../Screenshots/15_Workflow_Final.png" });

        await Expect(page.Locator("text=Personal")).ToBeVisibleAsync();
        await Expect(page.Locator("text=Shopping")).ToBeVisibleAsync();
        await Expect(page.Locator("text=Buy groceries")).ToBeVisibleAsync();
    }

    private async Task RegisterNewUser()
    {
        await page.GotoAsync($"{_baseUrl}/register");
        await page.Locator("#firstName").FillAsync("Test");
        await page.Locator("#lastName").FillAsync("User");
        await page.Locator("#email").FillAsync(_testEmail);
        await page.Locator("#username").FillAsync(_testUsername);
        await page.Locator("#password").FillAsync(_testPassword);
        await page.Locator("#registerForm").Locator("button[type='submit']").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private async Task RegisterAndLogin()
    {
        await RegisterNewUser();
    }

    private async Task CreateCategory(string name, string color)
    {
        await page.Locator("#addCategoryBtn").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.Locator("#categoryName").FillAsync(name);
        await page.Locator("#categoryColor").FillAsync(color);
        await page.Locator("#categoryForm").Locator("button[type='submit']").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private async Task CreateSubjectInFirstCategory(string subjectName)
    {
        var category = page.Locator(".categories-list >> text=University").First;
        await category.ClickAsync();

        var openModalBtn = page.Locator("button[title='Add subject']").First;
        await openModalBtn.ClickAsync();

        await page.Locator("#subjectModal:not(.hidden)").WaitForAsync();

        await page.Locator("#subjectName").FillAsync(subjectName);

        await page.Locator("#subjectForm button[type='submit']").ClickAsync();

        await page.Locator("#subjectModal.hidden").WaitForAsync();
        }

    private async Task CreateTask(string title, string description)
    {
        await page.Locator("#addTaskBtn").ClickAsync();
        await page.Locator("#taskModal").WaitForAsync(new() { State = WaitForSelectorState.Visible });

        var tomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm");
        await page.Locator("#taskTitle").FillAsync(title);
        await page.Locator("#taskDescription").FillAsync(description);
        await page.Locator("#taskDeadline").FillAsync(tomorrow);
        await page.Locator("#taskForm button[type='submit']").ClickAsync();

        await page.Locator("#taskModal").WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }

    [TearDown]
    public async Task Teardown()
    {
        await page.CloseAsync();
        await browser.DisposeAsync();
    }
}