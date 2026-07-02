using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SmartTaskHub.Infrastructure.Persistence;

namespace SmartTaskHub.Application.Tests
{
    public abstract class TestDatabaseBase : IDisposable
    {
        private readonly SqliteConnection _connection;

        protected TestDatabaseBase()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();
        }

        protected AppDbContext CreateContext()
        {
            var option = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            var context = new AppDbContext(option);
            context.Database.EnsureCreated();
            return context;
        }

        public void Dispose()
        {
            _connection.Dispose();
        }
    }
}
