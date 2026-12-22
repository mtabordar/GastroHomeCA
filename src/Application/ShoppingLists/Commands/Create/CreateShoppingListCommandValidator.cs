namespace GastroHomeCA.Application.ShoppingLists.Commands.Create;

using FluentValidation;

/// <summary>
/// Validates the CreateShoppingListCommand before it's sent.
/// </summary>
public class CreateShoppingListCommandValidator : AbstractValidator<CreateShoppingListCommand>
{
    public CreateShoppingListCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Shopping list name is required.")
            .MaximumLength(200).WithMessage("Shopping list name cannot exceed 200 characters.");
    }
}