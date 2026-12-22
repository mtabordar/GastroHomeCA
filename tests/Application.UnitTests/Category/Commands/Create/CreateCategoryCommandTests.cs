namespace GastroHomeCA.Application.UnitTests.Category.Commands.Create;

using GastroHomeCA.Application.Category.Commands.Create;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Domain.Entities;
using GastroHomeCA.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

public sealed class CreateCategoryCommandTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public CreateCategoryCommandTests()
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
    public async Task Handle_ShouldReturnNewCategoryId_WhenValidCommand()
    {
        // Arrange
        var handler = new CreateCategoryCommandHandler(_context);
        var command = new CreateCategoryCommand { Name = "Groceries" };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldBeGreaterThan(0);
        (await _context.Categories.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Handle_ShouldCreateCategoryWithTrimmedName()
    {
        // Arrange
        var handler = new CreateCategoryCommandHandler(_context);
        var command = new CreateCategoryCommand { Name = "  Groceries  " };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        (await _context.Categories.SingleAsync()).Name.ShouldBe("Groceries");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenNameAlreadyExists()
    {
        // Arrange
        var existing = new Category();
        existing.Create("Groceries");
        _context.Categories.Add(existing);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new CreateCategoryCommandHandler(_context);
        var command = new CreateCategoryCommand { Name = "Groceries" };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<CategoryAlreadyExistsException>();
        (await _context.Categories.CountAsync()).ShouldBe(1);
    }
}