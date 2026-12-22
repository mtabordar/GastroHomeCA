namespace GastroHomeCA.Application.UnitTests.Category.Commands.Delete;

using GastroHomeCA.Application.Category.Commands.Delete;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Domain.Entities;
using GastroHomeCA.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

public sealed class DeleteCategoryCommandTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public DeleteCategoryCommandTests()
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
    public async Task Handle_ShouldDeleteCategory_WhenNotInUse()
    {
        // Arrange
        var category = new Category();
        category.Create("Groceries");
        _context.Categories.Add(category);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new DeleteCategoryCommandHandler(_context);
        var command = new DeleteCategoryCommand { Id = category.Id };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        (await _context.Categories.CountAsync()).ShouldBe(0);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCategoryNotFound()
    {
        // Arrange
        var handler = new DeleteCategoryCommandHandler(_context);
        var command = new DeleteCategoryCommand { Id = 999 };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCategoryInUseByProduct()
    {
        // Arrange
        var category = new Category();
        category.Create("Groceries");
        _context.Categories.Add(category);

        var product = new Product();
        product.Create("Milk", "Groceries", null, 3.50m);
        _context.Products.Add(product);

        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new DeleteCategoryCommandHandler(_context);
        var command = new DeleteCategoryCommand { Id = category.Id };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<ValidationException>();
        (await _context.Categories.CountAsync()).ShouldBe(1);
    }
}