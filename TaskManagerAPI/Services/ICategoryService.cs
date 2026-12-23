using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    public interface ICategoryService
    {
        Task<PagedResult<CategoryDto>> GetAllAsync(int userId, CategoryQueryParameter param);
        Task<CategoryDto?> GetByIdAsync(int userId, int id);
        Task<CategoryDto> CreateAsync(int userId, CategoryDto dto);
        Task<CategoryDto?> UpdateAsync(int userId, int id, CategoryDto dto);
        Task<bool> DeleteAsync(int userId, int id);
    }
}