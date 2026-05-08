using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Category;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        private readonly ICategoryService _categoryService = categoryService;

        [HttpGet("{categoryId}")]
        public async Task<IActionResult> GetCategoryById(int categoryId)
        {
            if (categoryId <= 0)
                return BadRequest("Invalid category ID");

            var category = await _categoryService.GetCategoryByIdAsync(categoryId);

            if (category == null)
                return NotFound("Category not found");

            return Ok(category);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto categoryDto)
        {
            var createdCategoryId = await _categoryService.CreateCategoryAsync(categoryDto);
            var createdCategory = await _categoryService.GetCategoryByIdAsync(createdCategoryId);

            return CreatedAtAction(nameof(GetCategoryById), new { categoryId = createdCategoryId }, createdCategory);
        }

        [HttpPut("{categoryId}")]
        public async Task<IActionResult> UpdateCategory(int categoryId, [FromBody] UpdateCategoryDto categoryDto)
        {
            await _categoryService.UpdateCategoryAsync(categoryId, categoryDto);
            return NoContent();
        }

        [HttpDelete("{categoryId}")]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            await _categoryService.DeleteCategoryAsync(categoryId);
            return NoContent();
        }
    }
}
