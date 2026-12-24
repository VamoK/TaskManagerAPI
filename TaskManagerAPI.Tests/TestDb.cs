using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Tests
{
    /// <summary>
    /// A fresh, empty, in-memory SQLite database for one test.
    /// Every test creates its own, so tests can never affect each other.
    /// </summary>
    public sealed class TestDb : IDisposable
    {
        private readonly SqliteConnection _connection;

        public AppDbContext Context { get; }

        public TestDb()
        {
            // The in-memory database disappears when the connection closes,
            // so we keep it open for the life of the test
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();   // builds the tables from your model
        }

        public User AddUser(string email)
        {
            var user = new User { Email = email, PasswordHash = "not-a-real-hash" };
            Context.Users.Add(user);
            Context.SaveChanges();
            return user;
        }

        public Category AddCategory(int userId, string name)
        {
            var category = new Category { Name = name, UserId = userId };
            Context.Categories.Add(category);
            Context.SaveChanges();
            return category;
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}