using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;

namespace YumBlazor.Tests;

/// <summary>
/// A fresh in-memory SQLite database per test. SQLite (not the EF InMemory provider)
/// so foreign keys and cascade deletes behave like the real YumBlazor.db.
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public const string UserId = "user-1";
    public const string OtherUserId = "user-2";

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var context = CreateContext();
        context.Database.EnsureCreated();

        context.Users.AddRange(
            new ApplicationUser { Id = UserId, UserName = "customer@example.test", Email = "customer@example.test" },
            new ApplicationUser { Id = OtherUserId, UserName = "other@example.test", Email = "other@example.test" });

        // Categories 1-3 come from HasData in ApplicationDbContext.
        context.Products.AddRange(
            new Product { Id = 1, Name = "Bowl with beef", Price = 45m, CategoryId = 1 },
            new Product { Id = 2, Name = "Roll with chicken", Price = 25m, CategoryId = 1 },
            new Product { Id = 3, Name = "Mini Tartine Bread", Price = 15m, CategoryId = 2 });

        context.SaveChanges();
    }

    public ApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
