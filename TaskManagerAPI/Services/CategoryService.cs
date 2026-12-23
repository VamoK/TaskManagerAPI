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

        public async Task<PagedResult<CategoryDto>> GetAllAsync(int userId, CategoryQueryParameter param)
        {
            IQueryable<Category> query = _db.Categories.Where(c => c.UserId == userId);

            if(param.Search != null)
            {
                var term = param.Search;

                query = query.Where(c => c.Name.Contains(term));
            }

            // Count BEFORE paging, so the client knows the total number of matches
            var totalCount = await query.CountAsync();

            // Sorting uses a fixed list of allowed fields. Never sort by a raw string from the client
            bool desc = string.Equals(param.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Category> ordered = param.SortBy?.ToLowerInvariant() switch
            {
                "Name" => desc ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name)
            };

            // Tie-breaker: without it, categories with equal values can swap places between pages
            var categories = await ordered
                .ThenBy(c => c.Id)
                .Skip((param.Page - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            return new PagedResult<CategoryDto>
            {
                Items = categories.Select(ToDto),
                Page = param.Page,
                PageSize = param.PageSize,
                TotalCount = totalCount
            };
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