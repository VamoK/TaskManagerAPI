using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {

            return Ok(await _categoryService.GetAllAsync());
        }

        [HttpGet]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null) return NotFound("Category not found");

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CategoryDto dto)
        {
            var category = new Category { Name = dto.Name };
            _Context.Categories.Add(category);
            await _Context.SaveChangesAsync();

            dto.Id = category.Id;
            return Created($"api/categories/{category.Id}", dto);
        }

        [HttpPut]
        public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, CategoryDto dto)
        {
            var query = await _Context.Categories.FindAsync(id);

            if (query == null) return NotFound("Category not found");

            query.Name = dto.Name;

            await _Context.SaveChangesAsync();

            return Ok(new CategoryDto { Id = query.Id, Name = query.Name });
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var query = await _Context.Categories.FindAsync(id);

            if (query == null) return NotFound("Category Not Found");

            _Context.Remove(query);
            await _Context.SaveChangesAsync();

            return NoContent();
        }
        
    }
}
