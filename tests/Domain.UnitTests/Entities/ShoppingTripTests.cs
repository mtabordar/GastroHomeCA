namespace GastroHomeCA.Domain.UnitTests.Entities;

using GastroHomeCA.Domain.Entities;
using Xunit;
using Shouldly;

public class ShoppingTripTests
{
    [Fact]
    public void Create_ShouldSetProperties()
    {
        // Arrange
        var trip = new ShoppingTrip();
        var tripDate = new DateTime(2026, 1, 15);

        // Act
        trip.Create(tripDate, "Weekly shop");

        // Assert
        trip.TripDate.ShouldBe(tripDate.Date);
        trip.Note.ShouldBe("Weekly shop");
    }

    [Fact]
    public void Create_ShouldThrow_WhenTripDateDefault()
    {
        // Arrange
        var trip = new ShoppingTrip();

        // Act
        var exception = Record.Exception(() => trip.Create(default));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldNormalizeWhitespaceNote()
    {
        // Arrange
        var trip = new ShoppingTrip();

        // Act
        trip.Create(new DateTime(2026, 1, 15), "   ");

        // Assert
        trip.Note.ShouldBeNull();
    }

    [Fact]
    public void AddItem_ShouldReturnItem_WithValidData()
    {
        // Arrange
        var trip = new ShoppingTrip();
        trip.Create(new DateTime(2026, 1, 15));
        trip.Id = 5;

        // Act
        var item = trip.AddItem(1, 2, 3.50m);

        // Assert
        item.ShoppingTripId.ShouldBe(5);
        item.ProductId.ShouldBe(1);
        item.Quantity.ShouldBe(2);
        item.PricePaid.ShouldBe(3.50m);
    }

    [Fact]
    public void AddItem_ShouldThrow_WhenQuantityZero()
    {
        // Arrange
        var trip = new ShoppingTrip();
        trip.Create(new DateTime(2026, 1, 15));
        trip.Id = 5;

        // Act
        var exception = Record.Exception(() => trip.AddItem(1, 0, 3.50m));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void AddItem_ShouldThrow_WhenPricePaidNegative()
    {
        // Arrange
        var trip = new ShoppingTrip();
        trip.Create(new DateTime(2026, 1, 15));
        trip.Id = 5;

        // Act
        var exception = Record.Exception(() => trip.AddItem(1, 1, -0.01m));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }
}