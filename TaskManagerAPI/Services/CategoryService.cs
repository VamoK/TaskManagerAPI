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

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<CategoryDto> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<CategoryDto> UpdateAsync(int id, CategoryDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
