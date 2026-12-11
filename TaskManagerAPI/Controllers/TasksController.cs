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

        //Lets apply CRUD operations to our TaskItem model

        //C => Create a new task
        [HttpPost]
        public ActionResult<IEnumerable<TaskItem>> CreateTask(TaskItem task)
        {
            //Increment the ID for each task
            task.Id = _nextId++;

            //add task to the list
            _tasks.Add(task);

            return Ok(task);
        }


        //R => Read Task(s)
        //Get all tasks in the list
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> getAllTask()
        {
            return Ok(_tasks);
        }

        //Get a specific task by ID
        [HttpGet("{Id}")]
        public ActionResult<TaskItem> getTaskByID(int id)
        {
            //Get the data in the list by ID
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            //Check for null then return a 404 if not found
            if (task == null)
            {  
                return NotFound("Task not found. Please verify the task ID and search again");
            }

            //Return the task if found
            return Ok(task);
        }

        //GET : Get all tasks by status
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasksByStatus([FromQuery] bool? completed)
        {
            //Get all tasks if no status is provided
            var tasks = completed.HasValue ? _tasks.Where(t => t.IsCompleted == completed.Value).ToList() : _tasks;

            return Ok(tasks);
        }

        //U => Update a task
        [HttpPut("{Id}")]
        public ActionResult<TaskItem> updteTask(int id, TaskItem updatedTask)
        {
            //Get the task by ID first
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            //If null return a 404
            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");

            //Update the task
            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;

            //return the updated task
            return Ok(task);
        }

        //P => Patch
        [HttpPatch("{Id}")]
        public ActionResult<TaskItem> PatchTask(int id, [FromQuery] bool? completed)
        {
            //Get the task by ID first
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            //If null return a 404
            if (task == null) return NotFound("Task not found. Please verify the task ID and search again");
            //Update the task status if provided
            if (completed.HasValue)
            {
                task.IsCompleted = completed.Value;
            }
            //return the updated task
            return Ok(task);
        }
    }
}
