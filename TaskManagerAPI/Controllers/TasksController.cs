using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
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
        public async Task<ActionResult<TaskItem>> CreateTask(TaskRequestDto dto)
        {

            //Check if the category exists in the database
            if (dto.CategoryId.HasValue && !await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                return BadRequest("Category does not exist");
            //Add data to the task
            item.Id = 0;
            item.CreatedAt = DateTime.UtcNow;

            //Save task to the database
            _context.Add(item);

            //Save data to the DB
            _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateTask), new { id = item.Id }, item);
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
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTaskItems([FromQuery] bool? complete)
        {
            //Get all tasks from the database
            //return a list from the query
            var tasks = _context.TaskItems.AsQueryable();

            //check if the parameter/attribute has a value
            if (complete.HasValue)
            {
                tasks = tasks.Where(t => t.IsCompleted == complete.Value);
            }

            //Return a list of all the Task Items within the search creteria

            return Ok(await tasks.ToListAsync());
        }

        //U => UPDATE TASK
        /** Update a task in the database
         * @param id - the id of the task to update
         * @param item - the updated task item
         * @return the updated task item
         */
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItem>> UpdateTaskItem(int id, TaskItem item)
        {
            //Get the task by ID
            var task = await _context.TaskItems.FindAsync(id);

            //Check if the task exists
            if(task == null) return NotFound("Task not put of the collecction. Please recheck the task id");

            //Update the task properties
            task.Title = item.Title;
            task.Description = item.Description;

            //Save changes to the database
            await _context.SaveChangesAsync();

            //return update task 
            return Ok(task);
        }

        //D => Delete Task
        /** Delete Task from the database
         *@param id - the id of the task to delete
         *return nothing
        */
       public async Task<ActionResult> DeleteTask(int id)
        {
            //Get the task to be deleted
            var task = await _context.TaskItems.FindAsync(id);

            //check if the tem is not null
            if (task == null) return NotFound("TAsk not found");

            _context.TaskItems.Remove(task);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //P => Patch
        /** Patch the completion status
         * @param id - ID of the task you want to patch
         * @param item - the task item with the updated properties
         * @return patched Task
         */
        public async Task<ActionResult<IEnumerable<TaskItem>>> PatchTask(int id, [FromQuery] bool? completed)
        {
            //Get the task by ID
            var task = await _context.TaskItems.FindAsync(id);

            //check if it exist in the DB
            if(task == null) return NotFound("Task not found");

            //check if the completed parameter has a value
            if (completed.HasValue)
            {
                task.IsCompleted = completed.Value;
                await _context.SaveChangesAsync();
            }

            return Ok(task);
        }
    }
}