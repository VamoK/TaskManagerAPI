using Microsoft.EntityFrameworkCore;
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

            taskItem.CreatedAt = DateTime.UtcNow;

            _db.TaskItems.Add(taskItem);

            await _db.SaveChangesAsync();
            //await _context.Entry(task).Reference(t => t.Category).LoadAsync();
            await _db.Entry(taskItem).Reference(t => t.Category).LoadAsync();

            return new TaskRequestDto { Title = taskItem.Title, Description = taskItem.Description, CategoryId = taskItem.CategoryId };
        }

        public async Task<bool> deleteTask(int id)
        {
            var query = await _db.TaskItems.FindAsync(id);

            if (query == null) return false;

            _db.TaskItems.Remove(query);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<TaskResponseDto> GetTaskByIdAsync(int id)
        {
            var task = await _db.TaskItems.FindAsync(id);

            if (task == null) return null;

            return new TaskResponseDto { Title = task.Title, Description = task.Description, CategoryId = task.CategoryId };
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksAsyn(bool? completed)
        {
            var query = _db.TaskItems.Include(t => t.Category).AsQueryable();

            if(completed.HasValue)
            {
                query = query.Where(t => t.IsCompleted == completed.Value);
            }

            var tasks = await query.ToListAsync();

            return tasks.Select(t => new TaskResponseDto { Title = t.Title , Description = t.Description, CategoryId  = t.CategoryId, CreatedAt = t.CreatedAt});
        }


        public async Task<TaskResponseDto> PatchTask(int id, bool? completed)
        {
            var query = await _db.TaskItems.FindAsync(id);

            if (query == null) return null;

            if(completed.HasValue)
            {
                query.IsCompleted = completed.Value;
            }

            await _db.SaveChangesAsync();

            return new TaskResponseDto { Title = query.Title, Description = query.Description, CategoryId = query.CategoryId, CreatedAt = query.CreatedAt };
        }

        public async Task<TaskResponseDto> UpdateTaskAsync(int id, TaskResponseDto dto)
        {
            var query = await _db.TaskItems.FindAsync(id);

            if (query == null) return null;

            query.Title = dto.Title;
            query.Description = dto.Description;
            query.CategoryId = dto.CategoryId;

            await _db.SaveChangesAsync();

            return new TaskResponseDto { Title = query.Title, Description = query.Description, CategoryId = query.CategoryId };
        }
    }
}
