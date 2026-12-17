namespace GastroHomeCA.Application.UnitTests.ShoppingTrips.Commands.Create;

using GastroHomeCA.Application.ShoppingTrips.Commands.Create;
using Xunit;
using Shouldly;

public class CreateShoppingTripCommandValidatorTests
{
    [Fact]
    public void Validate_ShouldPass_WhenValid()
    {
        // Arrange
        var validator = new CreateShoppingTripCommandValidator();
        var command = new CreateShoppingTripCommand { TripDate = new DateTime(2026, 1, 15), Note = "Weekly shop" };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldPass_WhenNoteNull()
    {
        // Arrange
        var validator = new CreateShoppingTripCommandValidator();
        var command = new CreateShoppingTripCommand { TripDate = new DateTime(2026, 1, 15), Note = null };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenNoteTooLong()
    {
        // Arrange
        var validator = new CreateShoppingTripCommandValidator();
        var command = new CreateShoppingTripCommand { TripDate = new DateTime(2026, 1, 15), Note = new string('x', 501) };

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Note");
    }
}