namespace GastroHomeCA.Application.ShoppingTrips.Commands.Create;

using FluentValidation;

/// <summary>
/// Validates the CreateShoppingTripCommand before it's sent.
/// </summary>
public class CreateShoppingTripCommandValidator : AbstractValidator<CreateShoppingTripCommand>
{
    public CreateShoppingTripCommandValidator()
    {
        RuleFor(x => x.TripDate)
            .NotEmpty().WithMessage("Trip date is required.");

        RuleFor(x => x.Note)
            .MaximumLength(500).When(x => x.Note != null)
            .WithMessage("Note cannot exceed 500 characters.");
    }
}