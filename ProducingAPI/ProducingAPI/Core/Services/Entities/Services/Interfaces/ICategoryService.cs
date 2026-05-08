using ProducingAPI.Core.Domain.DTOs.Entities.Category;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<GetCategoryDto>> GetAllCategoriesAsync();
        Task<GetCategoryDto> GetCategoryByIdAsync(int categoryId);
        Task<int> CreateCategoryAsync(CreateCategoryDto categoryDto);
        Task UpdateCategoryAsync(int categoryId, UpdateCategoryDto categoryDto);
        Task DeleteCategoryAsync(int categoryId);

        //Seeder
        Task SeedDefaultCategoriesAsync();
    }
}