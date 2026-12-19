using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerAPI.Models
{
    //To make title optional, we can use the nullable reference type feature in C# 8.0 and later. By adding a question mark (?) after the type,
    //we indicate that the property can be null. This allows us to create a task without providing a title, making it optional.

    //You can also add validation attributes to enforce certain rules, such as requiring a title or limiting the length of the title and description.
    [Table("Tasks")]
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Title is required.")]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        //Foreign key for Category
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
