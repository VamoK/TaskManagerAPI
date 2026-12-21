using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Dtos
{
    //What the client may send when creating or updating a task. This DTO can be used to validate the incoming data and ensure that it meets the requirements of the application.
    public class TaskRequestDto
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Title is required.")]
        public string? Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public int? CategoryId { get; set; }
    }

    //What the API will return
    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? userId { get; set; }
    }
}
