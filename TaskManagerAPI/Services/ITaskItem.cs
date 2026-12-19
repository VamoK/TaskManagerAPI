using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllAsync(bool? completed);
        Task<TaskResponseDto?> GetByIdAsync(int id);
        Task<TaskResult> CreateAsync(TaskRequestDto dto);
        Task<TaskResult> UpdateAsync(int id, TaskRequestDto dto);
        Task<TaskResponseDto?> PatchAsync(int id, bool? completed);
        Task<bool> DeleteAsync(int id);
    }
}