using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        //C => Create a task
        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> CreateTask(TaskRequestDto dto)
        {
            var result = await _taskService.CreateAsync(dto);

            if (result.Error == TaskError.CategoryNotFound)
                return BadRequest("Category does not exist");

            return CreatedAtAction(nameof(GetTaskById), new { id = result.Task!.Id }, result.Task);
        }

        //R => Get all tasks, optionally filtered by status
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetAllTasks([FromQuery] bool? completed)
        {
            return Ok(await _taskService.GetAllAsync(completed));
        }

        //R => Get one task by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            return Ok(task);
        }

        //U => Update a task
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, TaskRequestDto dto)
        {
            var result = await _taskService.UpdateAsync(id, dto);

            return result.Error switch
            {
                TaskError.TaskNotFound => NotFound("Task not found. Please verify the task ID and search again"),
                TaskError.CategoryNotFound => BadRequest("Category does not exist"),
                _ => Ok(result.Task)
            };
        }

        //P => Patch the completion status
        [HttpPatch("{id}")]
        public async Task<ActionResult<TaskResponseDto>> PatchTask(int id, [FromQuery] bool? completed)
        {
            var task = await _taskService.PatchAsync(id, completed);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            return Ok(task);
        }

        //D => Delete a task
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);

            if (!deleted) return NotFound("Task not found. Please verify the task ID and search again");

            return NoContent();
        }
    }
}