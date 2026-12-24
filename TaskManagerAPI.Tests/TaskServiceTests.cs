using TaskManagerAPI.Dtos;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task GetById_TaskOwnedByAnotherUser_ReturnsNull()
        {
            // Arrange: user A owns a task
            using var db = new TestDb();
            var userA = db.AddUser("a@example.com");
            var userB = db.AddUser("b@example.com");
            var service = new TaskService(db.Context);
            var created = await service.CreateAsync(userA.Id, new TaskRequestDto { Title = "A's task" });

            // Act: user B asks for it by its real ID
            var result = await service.GetByIdAsync(userB.Id, created.Task!.Id);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Update_TaskOwnedByAnotherUser_ReturnsTaskNotFound()
        {
            using var db = new TestDb();
            var userA = db.AddUser("a@example.com");
            var userB = db.AddUser("b@example.com");
            var service = new TaskService(db.Context);
            var created = await service.CreateAsync(userA.Id, new TaskRequestDto { Title = "Original" });

            var result = await service.UpdateAsync(userB.Id, created.Task!.Id,
                new TaskRequestDto { Title = "Hacked" });

            Assert.Equal(TaskError.TaskNotFound, result.Error);

            // The task is really unchanged
            var stillThere = await service.GetByIdAsync(userA.Id, created.Task.Id);
            Assert.Equal("Original", stillThere!.Title);
        }

        [Fact]
        public async Task Delete_TaskOwnedByAnotherUser_ReturnsFalseAndKeepsTask()
        {
            using var db = new TestDb();
            var userA = db.AddUser("a@example.com");
            var userB = db.AddUser("b@example.com");
            var service = new TaskService(db.Context);
            var created = await service.CreateAsync(userA.Id, new TaskRequestDto { Title = "Mine" });

            var deleted = await service.DeleteAsync(userB.Id, created.Task!.Id);

            Assert.False(deleted);
            Assert.NotNull(await service.GetByIdAsync(userA.Id, created.Task.Id));
        }

        [Fact]
        public async Task Create_WithAnotherUsersCategory_ReturnsCategoryNotFound()
        {
            using var db = new TestDb();
            var userA = db.AddUser("a@example.com");
            var userB = db.AddUser("b@example.com");
            var categoryOfA = db.AddCategory(userA.Id, "Private");
            var service = new TaskService(db.Context);

            var result = await service.CreateAsync(userB.Id,
                new TaskRequestDto { Title = "Sneaky", CategoryId = categoryOfA.Id });

            Assert.Equal(TaskError.CategoryNotFound, result.Error);
            Assert.Null(result.Task);
        }

        [Fact]
        public async Task GetAll_ReturnsOnlyTheCallersTasks()
        {
            using var db = new TestDb();
            var userA = db.AddUser("a@example.com");
            var userB = db.AddUser("b@example.com");
            var service = new TaskService(db.Context);
            await service.CreateAsync(userA.Id, new TaskRequestDto { Title = "A1" });
            await service.CreateAsync(userA.Id, new TaskRequestDto { Title = "A2" });
            await service.CreateAsync(userB.Id, new TaskRequestDto { Title = "B1" });

            var page = await service.GetAllAsync(userA.Id, new TaskQueryParameters());

            Assert.Equal(2, page.TotalCount);
            Assert.All(page.Items, t => Assert.StartsWith("A", t.Title));
        }
    }
}