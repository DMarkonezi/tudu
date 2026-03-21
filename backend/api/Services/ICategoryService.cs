namespace api.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using api.DTOs.Category;

    public interface ICategoryService
    {
        Task<CategoryDto> GetCategoryAsync(int id);
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<List<CategoryDto>> GetCategoriesByUserAsync(string userId);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request);
        Task<CategoryDto> UpdateCategoryAsync(int id, CreateCategoryRequest request);
        Task DeleteCategoryAsync(int id);
    }
}