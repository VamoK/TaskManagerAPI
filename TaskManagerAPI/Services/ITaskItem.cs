using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    public interface ITaskItem
    {
        Task<IEnumerable<TaskResponseDto>> GetTasksAsyn(bool? completed); 
        Task<TaskResponseDto> GetTaskByIdAsync(int id);
        Task<TaskRequestDto> CreateTaskAsync(TaskRequestDto dto);
        Task<TaskResponseDto> UpdateTaskAsync(int id, TaskResponseDto dto);
        Task<TaskResponseDto> PatchTask(int id, bool? completed);
        Task<bool> deleteTask(int id);

    }
}
