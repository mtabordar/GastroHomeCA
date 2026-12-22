namespace GastroHomeCA.Domain.UnitTests.Entities;

using GastroHomeCA.Domain.Entities;
using Xunit;
using Shouldly;

public class CategoryTests
{
    [Fact]
    public void Create_ShouldThrow_WhenNameEmpty()
    {
        // Arrange
        var category = new Category();

        // Act
        var exception = Record.Exception(() => category.Create(string.Empty));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldThrow_WhenNameWhitespace()
    {
        // Arrange
        var category = new Category();

        // Act
        var exception = Record.Exception(() => category.Create("   "));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldThrow_WhenNameTooLong()
    {
        // Arrange
        var category = new Category();
        var longName = new string('a', 101);

        // Act
        var exception = Record.Exception(() => category.Create(longName));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Create_ShouldSetTrimmedName()
    {
        // Arrange
        var category = new Category();

        // Act
        category.Create("  Groceries  ");

        // Assert
        category.Name.ShouldBe("Groceries");
    }

    [Fact]
    public void Update_ShouldThrow_WhenNameEmpty()
    {
        // Arrange
        var category = new Category();
        category.Create("Groceries");

        // Act
        var exception = Record.Exception(() => category.Update(string.Empty));

        // Assert
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Update_ShouldSetName()
    {
        // Arrange
        var category = new Category();
        category.Create("Groceries");

        // Act
        category.Update("  Household  ");

        // Assert
        category.Name.ShouldBe("Household");
    }
}