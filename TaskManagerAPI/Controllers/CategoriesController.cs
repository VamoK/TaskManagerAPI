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

            return Ok(query);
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

        
        
    }
}
