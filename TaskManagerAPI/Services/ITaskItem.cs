using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    /// <summary>
    /// Task operations. Every method takes the ID of the logged-in user,
    /// so a user can only ever touch their own tasks.
    /// </summary>
    public interface ITaskService
    {
        Task<PagedResult<TaskResponseDto>> GetAllAsync(int userId, TaskQueryParameters query);
        Task<TaskResponseDto?> GetByIdAsync(int userId, int id);
        Task<TaskResult> CreateAsync(int userId, TaskRequestDto dto);
        Task<TaskResult> UpdateAsync(int userId, int id, TaskRequestDto dto);
        Task<TaskResponseDto?> PatchAsync(int userId, int id, bool? completed);
        Task<bool> DeleteAsync(int userId, int id);
    }
}