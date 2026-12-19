namespace GastroHomeCA.Application.UnitTests.PurchaseHistory.Queries.GetPurchaseSummary;

using GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseSummary;
using Xunit;
using Shouldly;

public class GetPurchaseSummaryQueryValidatorTests
{
    [Fact]
    public void Validate_ShouldPass_WhenNoFilters()
    {
        // Arrange
        var validator = new GetPurchaseSummaryQueryValidator();
        var query = new GetPurchaseSummaryQuery();

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenFromDateAfterToDate()
    {
        // Arrange
        var validator = new GetPurchaseSummaryQueryValidator();
        var query = new GetPurchaseSummaryQuery(new DateTime(2026, 2, 1), new DateTime(2026, 1, 1));

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "From");
    }

    [Fact]
    public void Validate_ShouldFail_WhenProductIdNotPositive()
    {
        // Arrange
        var validator = new GetPurchaseSummaryQueryValidator();
        var query = new GetPurchaseSummaryQuery(ProductId: 0);

        // Act
        var result = validator.Validate(query);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "ProductId");
    }
}