using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    public class CategoryService : ICategoryService
    {
        public Task<CategoryDto> CreateAsync(CategoryDto dto)
        {
            throw new NotImplementedException();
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
