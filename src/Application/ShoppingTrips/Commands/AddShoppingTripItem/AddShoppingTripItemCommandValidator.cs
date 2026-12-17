namespace GastroHomeCA.Application.ShoppingTrips.Commands.AddShoppingTripItem;

using FluentValidation;

/// <summary>
/// Validates the AddShoppingTripItemCommand before it's sent.
/// </summary>
public class AddShoppingTripItemCommandValidator : AbstractValidator<AddShoppingTripItemCommand>
{
    public AddShoppingTripItemCommandValidator()
    {
        RuleFor(x => x.ShoppingTripId)
            .GreaterThan(0).WithMessage("Shopping trip ID must be greater than zero.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.PricePaid)
            .GreaterThanOrEqualTo(0).WithMessage("Price paid must be greater than or equal to zero.");
    }
}