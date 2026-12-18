using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class TaskItemService : ITaskItem
    {
        private readonly AppDbContext _db;

        public TaskItemService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<TaskRequestDto> CreateTaskAsync(TaskRequestDto dto)
        {
            var taskItem = new TaskItem { Title = dto.Title, Description = dto.Description, CategoryId = dto.CategoryId};

            _db.TaskItems.Add(taskItem);

            await _db.SaveChangesAsync();

            return new TaskRequestDto { Title = taskItem.Title, Description = taskItem.Description, CategoryId = taskItem.CategoryId };
        }

        public Task<TaskResponseDto> GetTaskByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TaskResponseDto>> GetTasksAsyn(bool completed)
        {
            throw new NotImplementedException();
        }

        public Task<TaskResponseDto> PatchTask(int id, bool completed)
        {
            throw new NotImplementedException();
        }

        public Task<TaskResponseDto> UpdateTaskAsync(TaskResponseDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
