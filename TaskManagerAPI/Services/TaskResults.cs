using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    public enum TaskError { None, TaskNotFound, CategoryNotFound }

    public record TaskResult(TaskResponseDto? Task, TaskError Error);
}