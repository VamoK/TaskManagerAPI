using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly List<TaskItem> _tasks = new List<TaskItem>();
        private static int _nextId = 1;

        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        //C => Create a new task
        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            task.Id = 0;
            task.CreatedAt = DateTime.UtcNow;

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        //R => Get all tasks, optionally filtered by status
        //GET api/tasks
        //GET api/tasks?completed=true
        //R => Get all, optionally filtered by status
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetAllTasks([FromQuery] bool? completed)
        {
            var query = _context.TaskItems.AsQueryable();

            if (completed.HasValue)
            {
                query = query.Where(t => t.IsCompleted == completed.Value);
            }

            return Ok(await query.ToListAsync());
        }

        //R => Get a specific task by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItem>> GetTaskById(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null)
            {
                return NotFound("Task not found. Please verify the task ID and search again");
            }

            return Ok(task);
        }

        //U => Update a task
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItem>> UpdateTask(int id, TaskItem updatedTask)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        //P => Patch the completion status
        [HttpPatch("{id}")]
        public async Task<ActionResult<TaskItem>> PatchTask(int id, [FromQuery] bool? completed)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            if (completed.HasValue)
            {
                task.IsCompleted = completed.Value;

                await _context.SaveChangesAsync();
            }

            return Ok(task);
        }

        //D => Delete a task
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            //204 No Content is the standard response for a successful delete
            return NoContent();
        }
    }
}