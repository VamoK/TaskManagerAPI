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
    }
}
