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

        //C => CREATE
        //POST : api/tasks
        [HttpPost]
        public ActionResult<TaskItem> CreateTask(TaskItem task)
        {
            //Assign a unique ID to the new task
            task.Id = _nextId++;
            //Add a timestamp to the task
            task.CreatedAt = DateTime.UtcNow;
            //Add the task to the list
            _tasks.Add(task);

            //return 400 if title is null or empty
            if (task.Title == null || task.Title == "")
            {
                //return bad request if title is null or empty
                return BadRequest("Title is required");
            }


            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        //R => READ
        //GET : api/tasks
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasks()
        {
            //Get All Task 
            return Ok(_tasks);
        }

        //GET : api/tasks/{id}
        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetTaskById(int id)
        {
            //Check if there is a task with that ID
            var task = _tasks.FirstOrDefault(t => t.Id == id);


            if (task == null)
            {
                //return 404 if task is not found
                return NotFound("Task not found");
            }

            //return an object of the task
            return Ok(task);
        }

        //GET : api/tasks/{id}/completed=true
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetCompletedTasks([FromQuery] bool? completed)
        {
            //Check if the completed is true
            if (completed.HasValue)
            {
                //Get the value of completed
                bool isCompleted = completed.Value;

                //filter the task based on the completed value
                var task = _tasks.Where(t => t.IsCompleted == isCompleted).ToList();

                //return records based on the completed value
                return Ok(task);
            }


            //If query has no value, return all tasks
            return Ok(_tasks);
        }


        //U => UPDATE
        //PUT : api/tasks{id}
        [HttpPut("{id}")]
        public ActionResult<TaskItem> UpdateTask(int id, TaskItem UpdateTask)
        {
            //Get task by ID
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            //check if task is null
            if (task == null)
            {
                //Return 404 if task is not found
                return NotFound("Task not found");
            }

            //If task is not null, update the task properties
            task.Title = UpdateTask.Title;
            task.Description = UpdateTask.Description;
            task.IsCompleted = UpdateTask.IsCompleted;

            return Ok(task);
        }

        //D => DELETE
        //DELETE : api/tasks{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteTask(int id)
        {
            //First , we need to find the task by ID
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            //Check if task is null
            if(task == null)
            {
                //return 404 if task is not found
                return NotFound("Task not found");
            }

            //If task is not null, remove the task from the list
            _tasks.Remove(task);
            return Ok("Task deleted successfully");
        }

        //P => PATCH
        //PATCH : api/tasks/{id}/complete
        [HttpPatch("{id}/complete")]
        public ActionResult<TaskItem> patchTask(int id)
        {
            //Get task by ID
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            //check if task is null
            if (task == null)
            {
                //return 404 if task is not found
                return NotFound("Task not found");
            }

            //If task is not null, update the task properties
            task.IsCompleted = true;

            return Ok(task);

        }
    }
}
