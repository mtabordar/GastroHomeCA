namespace GastroHomeCA.Application.UnitTests.ShoppingTrips.Commands.AddShoppingTripItem;

using GastroHomeCA.Application.ShoppingTrips.Commands.AddShoppingTripItem;
using Xunit;
using Shouldly;

public class AddShoppingTripItemCommandValidatorTests
{
    [Fact]
    public void Validate_ShouldPass_WhenValid()
    {
        // Arrange
        var validator = new AddShoppingTripItemCommandValidator();
        var command = new AddShoppingTripItemCommand
        {
            ShoppingTripId = 1,
            ProductId = 2,
            Quantity = 3,
            PricePaid = 4.50m
        };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenShoppingTripIdZero()
    {
        // Arrange
        var validator = new AddShoppingTripItemCommandValidator();
        var command = new AddShoppingTripItemCommand
        {
            ShoppingTripId = 0,
            ProductId = 2,
            Quantity = 3,
            PricePaid = 4.50m
        };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors[0].PropertyName.ShouldBe("ShoppingTripId");
    }

    [Fact]
    public void Validate_ShouldFail_WhenProductIdZero()
    {
        // Arrange
        var validator = new AddShoppingTripItemCommandValidator();
        var command = new AddShoppingTripItemCommand
        {
            ShoppingTripId = 1,
            ProductId = 0,
            Quantity = 3,
            PricePaid = 4.50m
        };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "ProductId");
    }

    [Fact]
    public void Validate_ShouldFail_WhenQuantityZero()
    {
        // Arrange
        var validator = new AddShoppingTripItemCommandValidator();
        var command = new AddShoppingTripItemCommand
        {
            ShoppingTripId = 1,
            ProductId = 2,
            Quantity = 0,
            PricePaid = 4.50m
        };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Quantity");
    }

    [Fact]
    public void Validate_ShouldFail_WhenPricePaidNegative()
    {
        // Arrange
        var validator = new AddShoppingTripItemCommandValidator();
        var command = new AddShoppingTripItemCommand
        {
            ShoppingTripId = 1,
            ProductId = 2,
            Quantity = 1,
            PricePaid = -1m
        };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "PricePaid");
    }
}