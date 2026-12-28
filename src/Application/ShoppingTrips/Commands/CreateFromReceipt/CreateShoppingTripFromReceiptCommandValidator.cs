namespace GastroHomeCA.Application.ShoppingTrips.Commands.CreateFromReceipt;

using FluentValidation;

/// <summary>
/// Validates the CreateShoppingTripFromReceiptCommand before it's sent.
/// </summary>
public class CreateShoppingTripFromReceiptCommandValidator : AbstractValidator<CreateShoppingTripFromReceiptCommand>
{
    public CreateShoppingTripFromReceiptCommandValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one receipt item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Name)
                .NotEmpty().WithMessage("Item name cannot be empty.");

            item.RuleFor(i => i.Quantity)
                .GreaterThanOrEqualTo(1).WithMessage("Item quantity must be at least one.");

            item.RuleFor(i => i.PricePaid)
                .GreaterThanOrEqualTo(0).WithMessage("Item price paid must be greater than or equal to zero.");
        });
    }
}