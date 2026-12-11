using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly List<TaskItem> _tasks = new List<TaskItem>();
        private static int _nextId = 1;

        //C => Create a new task
        [HttpPost]
        public ActionResult<TaskItem> CreateTask(TaskItem task)
        {
            task.Id = _nextId++;
            task.CreatedAt = DateTime.UtcNow;
            _tasks.Add(task);

            //201 Created, with a Location header pointing to the new task
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        //R => Get all tasks, optionally filtered by status
        //GET api/tasks
        //GET api/tasks?completed=true
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAllTasks([FromQuery] bool? completed)
        {
            var tasks = completed.HasValue
                ? _tasks.Where(t => t.IsCompleted == completed.Value).ToList()
                : _tasks;

            return Ok(tasks);
        }

        //R => Get a specific task by ID
        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetTaskById(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound("Task not found. Please verify the task ID and search again");
            }

            return Ok(task);
        }

        //U => Update a task
        [HttpPut("{id}")]
        public ActionResult<TaskItem> UpdateTask(int id, TaskItem updatedTask)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;

            return Ok(task);
        }

        //P => Patch the completion status
        [HttpPatch("{id}")]
        public ActionResult<TaskItem> PatchTask(int id, [FromQuery] bool? completed)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            if (completed.HasValue)
            {
                task.IsCompleted = completed.Value;
            }

            return Ok(task);
        }

        //D => Delete a task
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            _tasks.Remove(task);

            //204 No Content is the standard response for a successful delete
            return NoContent();
        }
    }
}