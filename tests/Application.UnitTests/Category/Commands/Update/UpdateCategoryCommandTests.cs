namespace GastroHomeCA.Application.UnitTests.Category.Commands.Update;

using GastroHomeCA.Application.Category.Commands.Update;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Domain.Entities;
using GastroHomeCA.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

public sealed class UpdateCategoryCommandTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public UpdateCategoryCommandTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task Handle_ShouldUpdateCategoryName()
    {
        // Arrange
        var category = new Category();
        category.Create("Groceries");
        _context.Categories.Add(category);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateCategoryCommandHandler(_context);
        var command = new UpdateCategoryCommand { Id = category.Id, Name = "Household" };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        (await _context.Categories.SingleAsync()).Name.ShouldBe("Household");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCategoryNotFound()
    {
        // Arrange
        var handler = new UpdateCategoryCommandHandler(_context);
        var command = new UpdateCategoryCommand { Id = 999, Name = "Household" };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenNewNameAlreadyExists()
    {
        // Arrange
        var first = new Category();
        first.Create("Groceries");
        var second = new Category();
        second.Create("Household");
        _context.Categories.AddRange(first, second);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateCategoryCommandHandler(_context);
        var command = new UpdateCategoryCommand { Id = second.Id, Name = "Groceries" };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<CategoryAlreadyExistsException>();
    }
}