using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;

        public TaskService(AppDbContext db)
        {
            _db = db;
        }

        private static TaskResponseDto ToDto(TaskItem t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            IsCompleted = t.IsCompleted,
            CreatedAt = t.CreatedAt,
            CategoryId = t.CategoryId,
            CategoryName = t.Category?.Name,
            
        };

        public async Task<IEnumerable<TaskResponseDto>> GetAllAsync(int userId, bool? completed)
        {
            // Start from the user's own tasks only
            var query = _db.TaskItems
                .Include(t => t.Category)
                .Where(t => t.UserId == userId);

            if (completed.HasValue)
            {
                query = query.Where(t => t.IsCompleted == completed.Value);
            }

            var tasks = await query.ToListAsync();
            return tasks.Select(ToDto);
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int userId, int id)
        {
            // Matching the owner here means someone else's task looks like it doesn't exist
            var task = await _db.TaskItems
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            return task == null ? null : ToDto(task);
        }

        public async Task<TaskResult> CreateAsync(int userId, TaskRequestDto dto)
        {
            if (dto.CategoryId.HasValue &&
                !await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            {
                return new TaskResult(null, TaskError.CategoryNotFound);
            }

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UserId = userId   // The owner comes from the token, never from the request body
            };

            _db.TaskItems.Add(task);
            await _db.SaveChangesAsync();
            await _db.Entry(task).Reference(t => t.Category).LoadAsync();

            return new TaskResult(ToDto(task), TaskError.None);
        }

        public async Task<TaskResult> UpdateAsync(int userId, int id, TaskRequestDto dto)
        {
            var task = await _db.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return new TaskResult(null, TaskError.TaskNotFound);

            if (dto.CategoryId.HasValue &&
                !await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            {
                return new TaskResult(null, TaskError.CategoryNotFound);
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.CategoryId = dto.CategoryId;

            await _db.SaveChangesAsync();
            await _db.Entry(task).Reference(t => t.Category).LoadAsync();

            return new TaskResult(ToDto(task), TaskError.None);
        }

        public async Task<TaskResponseDto?> PatchAsync(int userId, int id, bool? completed)
        {
            var task = await _db.TaskItems
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return null;

            if (completed.HasValue)
            {
                task.IsCompleted = completed.Value;
                await _db.SaveChangesAsync();
            }

            return ToDto(task);
        }

        public async Task<bool> DeleteAsync(int userId, int id)
        {
            var task = await _db.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return false;

            _db.TaskItems.Remove(task);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}