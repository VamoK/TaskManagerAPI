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

        public async Task<PagedResult<TaskResponseDto>> GetAllAsync(int userId, TaskQueryParameters q)
        {
            // Start from this user's tasks only
            IQueryable<TaskItem> query = _db.TaskItems
                .Include(t => t.Category)
                .Where(t => t.UserId == userId);

            if (q.Completed.HasValue)
            {
                query = query.Where(t => t.IsCompleted == q.Completed.Value);
            }

            if(q.Search != null)
            {
                var term = q.Search;

                query = query.Where(t => t.Title.Contains(term) || (t.Description != null && t.Description.Contains(term)));
            }

            // Count BEFORE paging, so the client knows the total number of matches
            var totalCount = await query.CountAsync();

            // Sorting uses a fixed list of allowed fields. Never sort by a raw string from the client
            bool desc = string.Equals(q.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<TaskItem> ordered = q.SortBy?.ToLowerInvariant() switch
            {
                "title" => desc ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
                "iscompleted" => desc ? query.OrderByDescending(t => t.IsCompleted) : query.OrderBy(t => t.IsCompleted),
                _ => desc ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
            };

            // Tie-breaker: without it, tasks with equal values can swap places between pages
            var tasks = await ordered
                .ThenBy(t => t.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync();

            return new PagedResult<TaskResponseDto>
            {
                Items = tasks.Select(ToDto),
                Page = q.Page,
                PageSize = q.PageSize,
                TotalCount = totalCount
            };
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
            // The category must exist AND belong to the caller
            if (dto.CategoryId.HasValue &&
                !await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId && c.UserId == userId))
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
                !await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId && c.UserId == userId))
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