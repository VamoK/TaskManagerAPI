using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class CategoryService : ICategoryService
    {

        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<CategoryDto> CreateAsync(CategoryDto dto)
        {
            var category = new Category { Name = dto.Name };

            _db.Categories.Add(category);

            await _db.SaveChangesAsync();

            return new CategoryDto { Id = category.Id, Name = category.Name };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var del = await _db.Categories.FindAsync(id);

            if(del == null)
            {
                return false;
            }

            _db.Categories.Remove(del);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            return await _db.Categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToListAsync();
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);

            if (category == null) return null;

            return new CategoryDto { Id = category.Id, Name = category.Name };
        }

        public async Task<CategoryDto> UpdateAsync(int id, CategoryDto dto)
        {
            var category = await _db.Categories.FindAsync(id);

            if (category == null) return null;

            category.Name = dto.Name;

            await _db.SaveChangesAsync();

            return new CategoryDto { Id = category.Id, Name = category.Name };
        }
    }
}
