using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly ITaskItem _taskItem;

        public TasksController(ITaskItem taskItem)
        {
            _taskItem = taskItem;
        }

        private static TaskResponseDto ToDto(TaskItem t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            IsCompleted = t.IsCompleted,
            CreatedAt = t.CreatedAt,
            CategoryId = t.CategoryId,
            CategoryName = t.Category?.Name
        };

        //USE CRUD operations for tasks

        //C => CREATE TASK
        //POST: api/tasks
        /**
         * Create a new task in the database
         * @param item - the task item to create
         * @return the created task item
         */
        [HttpPost]
        public async Task<ActionResult<TaskRequestDto>> CreateTask(TaskRequestDto dto)
        {

            //Check if the category exists in the database
            /*if (dto.CategoryId.HasValue && !await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                return BadRequest("Category does not exist");*/


            var task = await _taskItem.CreateTaskAsync(dto);

            return CreatedAtAction(nameof(GetTAskById), new TaskRequestDto { Title = task.Title , Description = task.Description, CategoryId = task.CategoryId});

        }

        //R => READ TASKS
        //GET: api/tasks
        /**
         * Get all tasks from the database
         * Also get tasks based on the query parameters passed in the request
         * @param complete - optional query parameter to filter tasks based on completion status
         * @return List of tasks
         */
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTaskItems([FromQuery] bool? completed)
        {
            var query = await _taskItem.GetTasksAsyn(completed);

            return Ok(query);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTAskById(int id)
        {
            var task = await _taskItem.GetTaskByIdAsync(id);

            if (task == null) return NotFound("Task not found");

            return Ok(task);
        }

        //U => UPDATE TASK
        /** Update a task in the database
         * @param id - the id of the task to update
         * @param item - the updated task item
         * @return the updated task item
         */
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> UpdateTaskItem(int id, TaskResponseDto dto)
        {
            //Get the task by ID
            var task = await _taskItem.UpdateTaskAsync(id , dto);

            //Check if the task exists
            if(task == null) return NotFound("Task not put of the collecction. Please recheck the task id");

            //return update task 
            return Ok(task);
        }

        //D => Delete Task
        /** Delete Task from the database
         *@param id - the id of the task to delete
         *return nothing
        */
        [HttpDelete("{id}")]
       public async Task<ActionResult> DeleteTask(int id)
        {
            //Get the task to be deleted
            var task = await _taskItem.deleteTask(id);

            //check if the tem is not null
            if (task == false) return NotFound("Task not found");

            return NoContent();
        }

        //P => Patch
        /** Patch the completion status
         * @param id - ID of the task you want to patch
         * @param item - the task item with the updated properties
         * @return patched Task
         */
        [HttpPatch("{id}")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> PatchTask(int id, [FromQuery] bool? completed)
        {
            //Get the task by ID
            var task = await _taskItem.PatchTask(id , completed);

            //check if it exist in the DB
            if(task == null) return NotFound("Task not found");

            return Ok(task);
        }
    }
}