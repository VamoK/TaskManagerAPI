using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _Context;

        public CategoriesController(AppDbContext context)
        {
            _Context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _Context.Categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToListAsync();

            return Ok(categories);
        }

        [HttpGet]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var query = await _Context.Categories.FindAsync(id);

            if (query == null) return NotFound("Category not found");

            return Ok(new CategoryDto { Id = query.Id, Name = query.Name});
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
