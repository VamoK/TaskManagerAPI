using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        //One-to-many relationship with TaskItem
        public List<TaskItem> Tasks { get; set; } = new();

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
