namespace api.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using api.DTOs.Category;
    using api.Exceptions;
    using api.Models;
    using api.Repositories;

    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryDto> GetCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                throw new NotFoundException("Category not found");
            return MapToDto(category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(MapToDto).ToList();
        }

        public async Task<List<CategoryDto>> GetCategoriesByUserAsync(string userId)
        {
            var categories = await _categoryRepository.GetByUserIdAsync(userId);
            return categories.Select(MapToDto).ToList();
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new BadRequestException("Name is required");

            if (request.UserId is <= 0 or null)
                throw new BadRequestException("User is required");

            var userId = request.UserId.ToString();

            var exists = await _categoryRepository.ExistsByNameAsync(request.Name, userId);
            
            if (exists)
                throw new BadRequestException("Category with this name already exists");

            if (!string.IsNullOrWhiteSpace(request.Color))
            {
                if (!IsValidHexColor(request.Color))
                    throw new BadRequestException("Color must be a valid hex color code");
            }

            var category = new Category
            {
                Name = request.Name,
                Color = request.Color ?? "#3498db",
                UserId = userId
            };

            await _categoryRepository.AddAsync(category);
            return MapToDto(category);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, CreateCategoryRequest request)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            
            if (category == null)
                throw new NotFoundException("Category not found");

            if (!string.IsNullOrWhiteSpace(request.Name))
            {   
                var newName = request.Name;

                if (newName != category.Name)
                {
                    var exists = await _categoryRepository
                        .ExistsByNameAsync(newName, category.UserId.ToString());

                    if (exists)
                        throw new BadRequestException("Category with this name already exists");
                }

                category.Name = newName;
            }

            if (!string.IsNullOrWhiteSpace(request.Color))
            {
                if (!IsValidHexColor(request.Color))
                    throw new BadRequestException("Color must be a valid hex color code");
            }

            await _categoryRepository.UpdateAsync(category);
            
            return MapToDto(category);
        }

        public async Task DeleteCategoryAsync(int id)
        {   
            if (id <= 0)
                throw new BadRequestException("Invalid category ID");

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                throw new NotFoundException("Category not found");

            await _categoryRepository.DeleteAsync(id);
        }

        private CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color
            };
        }

        private bool IsValidHexColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                return false;
            
            return Regex.IsMatch(color, @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$");
        }
    }
}