namespace GastroHomeCA.Application.ShoppingLists.Commands.AddShoppingListItem;

using FluentValidation;

/// <summary>
/// Validates the AddShoppingListItemCommand before it's sent.
/// </summary>
public class AddShoppingListItemCommandValidator : AbstractValidator<AddShoppingListItemCommand>
{
    public AddShoppingListItemCommandValidator()
    {
        RuleFor(x => x.ShoppingListId)
            .GreaterThan(0).WithMessage("Shopping list ID must be greater than zero.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.Note)
            .MaximumLength(500).When(x => x.Note != null)
            .WithMessage("Note cannot exceed 500 characters.");
    }
}