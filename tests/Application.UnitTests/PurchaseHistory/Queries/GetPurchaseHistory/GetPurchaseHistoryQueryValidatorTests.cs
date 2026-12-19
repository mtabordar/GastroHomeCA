namespace GastroHomeCA.Application.UnitTests.PurchaseHistory.Queries.GetPurchaseHistory;

using GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseHistory;
using Xunit;
using Shouldly;

public class GetPurchaseHistoryQueryValidatorTests
{
    [Fact]
    public void Validate_ShouldPass_WhenNoFilters()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery();

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldPass_WhenFromDateBeforeToDate()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31), 5, 10);

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldPass_WhenFromDateEqualsToDate()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(new DateTime(2026, 1, 15), new DateTime(2026, 1, 15));

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenFromDateAfterToDate()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(new DateTime(2026, 2, 1), new DateTime(2026, 1, 1));

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "From");
    }

    [Fact]
    public void Validate_ShouldPass_WhenOnlyFromProvided()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(new DateTime(2026, 1, 1));

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenProductIdNotPositive()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(ProductId: 0);

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "ProductId");
    }

    [Fact]
    public void Validate_ShouldFail_WhenShoppingTripIdNotPositive()
    {
        // Arrange
        var validator = new GetPurchaseHistoryQueryValidator();
        var query = new GetPurchaseHistoryQuery(ShoppingTripId: -1);

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "ShoppingTripId");
    }
}