using System.Security.Claims;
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

        // The ID of the logged-in user, read from the JWT's NameIdentifier claim
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> CreateTask(TaskRequestDto dto)
        {
            var result = await _taskService.CreateAsync(CurrentUserId, dto);

            if (result.Error == TaskError.CategoryNotFound)
                return BadRequest("Category does not exist");

            return CreatedAtAction(nameof(GetTaskById), new { id = result.Task!.Id }, result.Task);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskResponseDto>>> GetAllTasks([FromQuery] TaskQueryParameters query)
        {
            return Ok(await _taskService.GetAllAsync(CurrentUserId, query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
        {
            var task = await _taskService.GetByIdAsync(CurrentUserId, id);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, TaskRequestDto dto)
        {
            var result = await _taskService.UpdateAsync(CurrentUserId, id, dto);

            return result.Error switch
            {
                TaskError.TaskNotFound => NotFound("Task not found. Please verify the task ID and search again"),
                TaskError.CategoryNotFound => BadRequest("Category does not exist"),
                _ => Ok(result.Task)
            };
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<TaskResponseDto>> PatchTask(int id, [FromQuery] bool? completed)
        {
            var task = await _taskService.PatchAsync(CurrentUserId, id, completed);

            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _taskService.DeleteAsync(CurrentUserId, id);

            if (!deleted) return NotFound("Task not found. Please verify the task ID and search again");

            return NoContent();
        }
    }
}