using ProducingAPI.Core.Domain.DTOs.Entities.Category;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations
{
    public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;

        public async Task<GetCategoryDto> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId) ??
                throw new Exception("Category not found");

            return new GetCategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name
            };
        }

        public async Task<List<GetCategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(c => new GetCategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name
            }).ToList();
        }

        public async Task<int> CreateCategoryAsync(CreateCategoryDto categoryDto)
        {
            var category = new Category
            {
                Name = categoryDto.Name
            };

            await _categoryRepository.AddAsync(category);

            return category.CategoryId;
        }

        public async Task UpdateCategoryAsync(int categoryId, UpdateCategoryDto categoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId) ??
                throw new Exception("Category not found");

            category.Name = categoryDto.Name;

            await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            await _categoryRepository.DeleteAsync(categoryId);
        }

        //Seeder
        //Seed default product statuses
        public async Task SeedDefaultCategoriesAsync()
        {
            var requiredProductCategories = new List<Category>
            {
                new Category { Name = "Cat1" },
                new Category { Name = "Cat2" },
                new Category { Name = "Cat3" }
            };

            foreach (var c in requiredProductCategories)
            {
                var exists = await _categoryRepository.ExistsAsync(x => x.Name == c.Name);
                if (!exists)
                    await _categoryRepository.AddAsync(c);
            }
        }
    }
}
