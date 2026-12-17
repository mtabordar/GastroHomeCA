namespace GastroHomeCA.Domain.UnitTests.Entities;

using GastroHomeCA.Domain.Entities;
using Xunit;
using Shouldly;

public class PriceHistoryTests
{
    [Fact]
    public void Record_ShouldSetProperties()
    {
        // Arrange
        var priceHistory = new PriceHistory();
        var recordedDate = new DateTime(2026, 1, 15);

        // Act
        priceHistory.Record(1, 10.99m, recordedDate);

        // Assert
        priceHistory.ProductId.ShouldBe(1);
        priceHistory.Price.ShouldBe(10.99m);
        priceHistory.RecordedDate.ShouldBe(recordedDate);
    }

    [Fact]
    public void Record_ShouldThrow_WhenProductIdZero()
    {
        // Arrange
        var priceHistory = new PriceHistory();

        // Act
        var exception = Record.Exception(() =>
            priceHistory.Record(0, 10.99m, DateTime.UtcNow));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Record_ShouldThrow_WhenProductIdNegative()
    {
        // Arrange
        var priceHistory = new PriceHistory();

        // Act
        var exception = Record.Exception(() =>
            priceHistory.Record(-1, 10.99m, DateTime.UtcNow));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Record_ShouldThrow_WhenPriceNegative()
    {
        // Arrange
        var priceHistory = new PriceHistory();

        // Act
        var exception = Record.Exception(() =>
            priceHistory.Record(1, -0.01m, DateTime.UtcNow));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Record_ShouldNotThrow_WhenPriceZero()
    {
        // Arrange
        var priceHistory = new PriceHistory();

        // Act
        var exception = Record.Exception(() =>
            priceHistory.Record(1, 0m, DateTime.UtcNow));

        // Assert
        exception.ShouldBeNull();
        priceHistory.Price.ShouldBe(0m);
    }
}