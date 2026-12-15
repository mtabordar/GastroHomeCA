namespace GastroHomeCA.Application.UnitTests.Product.Commands.Create;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Product.Commands.Create;
using GastroHomeCA.Domain.Entities;
using GastroHomeCA.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

public sealed class CreateProductCommandTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public CreateProductCommandTests()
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
    public async Task Handle_ShouldReturnNewProductId_WhenValidCommand()
    {
        // Arrange
        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand { Name = "Test Product", Category = "Electronics", Barcode = "1234567", CurrentPrice = 29.99m };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldBeGreaterThan(0);
        (await _context.Products.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Handle_ShouldCreateProductWithCorrectData()
    {
        // Arrange
        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand { Name = "Product Name", Category = "Electronics", Barcode = "1234567", CurrentPrice = 29.99m };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var product = await _context.Products.SingleAsync();
        product.Name.ShouldBe("Product Name");
        product.Category.ShouldBe("Electronics");
        product.Barcode.ShouldBe("1234567");
        product.CurrentPrice.ShouldBe(29.99m);
    }

    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenBarcodeIsNull()
    {
        // Arrange
        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand { Name = "Product", Category = "Category", Barcode = null, CurrentPrice = 10.99m };

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        (await _context.Products.SingleAsync()).Barcode.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenBarcodeAlreadyExists()
    {
        // Arrange
        var existing = new Product();
        existing.Create("Existing", "Category", "1234567", 5.00m);
        _context.Products.Add(existing);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand { Name = "Duplicate", Category = "Category", Barcode = "1234567", CurrentPrice = 10.99m };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<ProductAlreadyExistsException>();
        (await _context.Products.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenNameIsEmpty()
    {
        // Arrange
        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand { Name = string.Empty, Category = "Category", Barcode = "12345", CurrentPrice = 10.99m };

        // Act & Assert
        var exception = await Record.ExceptionAsync(async () =>
            await handler.Handle(command, CancellationToken.None));

        exception.ShouldBeOfType<ArgumentException>();
    }
}