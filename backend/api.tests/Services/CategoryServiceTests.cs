using NUnit.Framework;
using Moq;
using api.Services;
using api.Repositories;
using api.Models;
using api.DTOs.Category;
using api.Exceptions;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;

namespace api.Tests.Services
{
    public class CategoryServiceTests
    {
        private Mock<ICategoryRepository> _repoMock;
        private CategoryService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<ICategoryRepository>();
            _service = new CategoryService(_repoMock.Object);
        }

        [Test]
        public void CreateCategory_ShouldThrow_WhenNameMissing()
        {
            var request = new CreateCategoryRequest { Name = "" };
            Assert.That(async () => await _service.CreateCategoryAsync(request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Name is required"));
        }

        [Test]
        public void CreateCategory_ShouldThrow_WhenUserMissing()
        {
            var request = new CreateCategoryRequest
            {
                Name = "Work",
                UserId = null
            };
            Assert.That(async () => await _service.CreateCategoryAsync(request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("User is required"));
        }

        [Test]
        public void CreateCategory_ShouldThrow_WhenDuplicateExists()
        {
            _repoMock.Setup(r => r.ExistsByNameAsync("Work", "1"))
                     .ReturnsAsync(true);

            var request = new CreateCategoryRequest
            {
                Name = "Work",
                UserId = 1
            };

            Assert.That(async () => await _service.CreateCategoryAsync(request),
                        Throws.TypeOf<BadRequestException>()
                              .With.Message.EqualTo("Category with this name already exists"));
        }

        [Test]
        public async Task CreateCategory_ShouldUseDefaultColor_WhenNull()
        {
            _repoMock.Setup(r => r.ExistsByNameAsync("Work", "1"))
                .ReturnsAsync(false);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
                .Callback<Category>(c => c.Id = 1)
                .Returns(Task.CompletedTask);

            var request = new CreateCategoryRequest
            {
                Name = "Work",
                UserId = 1,
                Color = null
            };

            var result = await _service.CreateCategoryAsync(request);

            Assert.Multiple(() =>
            {
                Assert.That(result.Color, Is.EqualTo("#3498db"));
                Assert.That(result.Id, Is.GreaterThan(0));
                Assert.That(Regex.IsMatch(result.Color, "^#([A-Fa-f0-9]{6})$"), Is.True,
                            "Color should be a valid hex code");
            });
        }

        [Test]
        public void GetCategory_ShouldThrow_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync((Category?)null);

            Assert.That(async () => await _service.GetCategoryAsync(1),
                        Throws.TypeOf<NotFoundException>()
                              .With.Message.EqualTo("Category not found"));
        }

        [Test]
        public async Task GetCategory_ShouldReturnDto_WhenExists()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(new Category
                     {
                         Id = 1,
                         Name = "Work",
                         Color = "#fff"
                     });

            var result = await _service.GetCategoryAsync(1);

            Assert.Multiple(() =>
            {
                Assert.That(result.Name, Is.EqualTo("Work").And.Not.Empty);
                Assert.That(result.Color, Is.EqualTo("#fff"));
                Assert.That(result.Id, Is.GreaterThan(0));
            });
        }

        [Test]
        public async Task GetAllCategories_ShouldReturnNonEmptyList()
        {
            _repoMock.Setup(r => r.GetAllAsync())
                     .ReturnsAsync(new List<Category>
                     {
                         new Category { Id = 1, Name = "Work", Color = "#fff" },
                         new Category { Id = 2, Name = "Home", Color = "#000" }
                     });

            var results = await _service.GetAllCategoriesAsync();

            Assert.Multiple(() =>
            {
                Assert.That(results, Is.Not.Empty);
                Assert.That(results.Select(c => c.Name), Does.Contain("Work"));
                Assert.That(results.Select(c => c.Name), Does.Contain("Home"));
            });
        }

        [Test]
        public async Task GetAllCategories_ShouldReturnEmptyList_WhenNoCategoriesExist()
        {
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Category>());
            var results = await _service.GetAllCategoriesAsync();
            Assert.That(results, Is.Empty);
        }

        [Test]
        public async Task GetCategoriesByUser_ShouldReturnCategories_WhenUserHasCategories()
        {
            _repoMock.Setup(r => r.GetByUserIdAsync("1"))
                     .ReturnsAsync(new List<Category>
                     {
                         new Category { Id = 1, Name = "Work", Color = "#fff", UserId = "1" },
                         new Category { Id = 2, Name = "Home", Color = "#000", UserId = "1" }
                     });

            var results = await _service.GetCategoriesByUserAsync("1");

            Assert.Multiple(() =>
            {
                Assert.That(results, Is.Not.Empty);
                Assert.That(results, Has.Count.EqualTo(2));
                Assert.That(results.Select(c => c.Name), Does.Contain("Work"));
                Assert.That(results.Select(c => c.Name), Does.Contain("Home"));
            });
        }

        [Test]
        public async Task GetCategoriesByUser_ShouldReturnEmptyList_WhenUserHasNoCategories()
        {
            _repoMock.Setup(r => r.GetByUserIdAsync("1"))
                     .ReturnsAsync(new List<Category>());

            var results = await _service.GetCategoriesByUserAsync("1");

            Assert.That(results, Is.Empty);
        }

        [Test]
        public void UpdateCategory_ShouldThrow_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync((Category?)null);

            var request = new CreateCategoryRequest { Name = "New" };

            Assert.That(async () => await _service.UpdateCategoryAsync(1, request),
                        Throws.TypeOf<NotFoundException>());
        }

        [Test]
        public void UpdateCategory_ShouldThrow_WhenDuplicateName()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(new Category
                     {
                         Id = 1,
                         Name = "Old",
                         UserId = "1"
                     });

            _repoMock.Setup(r => r.ExistsByNameAsync("New", "1"))
                     .ReturnsAsync(true);

            var request = new CreateCategoryRequest { Name = "New" };

            Assert.That(async () => await _service.UpdateCategoryAsync(1, request),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public async Task UpdateCategory_ShouldCallRepository_WhenValid()
        {
            var category = new Category
            {
                Id = 1,
                Name = "Old",
                UserId = "1"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(category);
            _repoMock.Setup(r => r.ExistsByNameAsync("New", "1"))
                     .ReturnsAsync(false);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Category>()))
                     .Returns(Task.CompletedTask);

            var request = new CreateCategoryRequest { Name = "New" };

            await _service.UpdateCategoryAsync(1, request);

            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Once);
        }

        [Test]
        public async Task UpdateCategory_ShouldUpdateNameCorrectly()
        {
            var category = new Category { Id = 1, Name = "Old", UserId = "1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
            _repoMock.Setup(r => r.ExistsByNameAsync("New", "1")).ReturnsAsync(false);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Category>())).Returns(Task.CompletedTask);
            var request = new CreateCategoryRequest { Name = "New" };
            var result = await _service.UpdateCategoryAsync(1, request);
            Assert.That(result.Name, Is.EqualTo("New"));
        }

        [Test]
        public void DeleteCategory_ShouldThrow_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync((Category?)null);

            Assert.That(async () => await _service.DeleteCategoryAsync(1),
                        Throws.TypeOf<NotFoundException>());
        }

        [Test]
        public async Task DeleteCategory_ShouldCallRepository_WhenExists()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(new Category { Id = 1 });
            _repoMock.Setup(r => r.DeleteAsync(1))
                     .Returns(Task.CompletedTask);

            await _service.DeleteCategoryAsync(1);

            _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Test]
        public void DeleteCategory_ShouldThrow_WhenIdIsNegative()
        {
            Assert.That(async () => await _service.DeleteCategoryAsync(-1),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public async Task CreateCategory_ShouldCallRepository_WhenValid()
        {
            _repoMock.Setup(r => r.ExistsByNameAsync("Work", "1")).ReturnsAsync(false);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Category>())).Returns(Task.CompletedTask);
            var request = new CreateCategoryRequest { Name = "Work", UserId = 1 };
            await _service.CreateCategoryAsync(request);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once);
        }

        [Test]
        public void CreateCategory_ShouldThrow_WhenColorInvalid()
        {
            var request = new CreateCategoryRequest { Name = "Work", UserId = 1, Color = "INVALID" };
            Assert.That(async () => await _service.CreateCategoryAsync(request),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public void CreateCategory_ShouldThrow_WhenUserIdIsZero()
        {
            var request = new CreateCategoryRequest { Name = "Work", UserId = 0 };
            Assert.That(async () => await _service.CreateCategoryAsync(request),
                        Throws.TypeOf<BadRequestException>());
        }

        [Test]
        public async Task CreateCategory_ShouldUseProvidedColor_WhenProvided()
        {
            _repoMock.Setup(r => r.ExistsByNameAsync("Work", "1")).ReturnsAsync(false);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
                .Callback<Category>(c => c.Id = 1)
                .Returns(Task.CompletedTask);
            var request = new CreateCategoryRequest { Name = "Work", UserId = 1, Color = "#FF0000" };
            var result = await _service.CreateCategoryAsync(request);
            Assert.That(result.Color, Is.EqualTo("#FF0000"));
        }
    }
}