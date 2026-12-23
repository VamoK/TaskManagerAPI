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

        private static CategoryDto ToDto(Category c) => new() { Id = c.Id, Name = c.Name, userId = c.UserId };

        public async Task<IEnumerable<CategoryDto>> GetAllAsync(int userId)
        {
            return await _db.Categories
                .Where(c => c.UserId == userId)
                .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, userId = c.UserId })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetByIdAsync(int userId, int id)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            return category == null ? null : ToDto(category);
        }

        public async Task<CategoryDto> CreateAsync(int userId, CategoryDto dto)
        {
            // The owner comes from the token, never from the request body
            var category = new Category { Name = dto.Name, UserId = userId };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            return ToDto(category);
        }

        public async Task<CategoryDto?> UpdateAsync(int userId, int id, CategoryDto dto)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null) return null;

            category.Name = dto.Name;
            await _db.SaveChangesAsync();

            return ToDto(category);
        }

        public async Task<bool> DeleteAsync(int userId, int id)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null) return false;

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}