namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseHistory;

using FluentValidation;

public class GetPurchaseHistoryQueryValidator : AbstractValidator<GetPurchaseHistoryQuery>
{
    public GetPurchaseHistoryQueryValidator()
    {
        RuleFor(x => x.From)
            .LessThanOrEqualTo(x => x.To)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("'From' date must be earlier than or equal to 'To' date.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue)
            .WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.ShoppingTripId)
            .GreaterThan(0)
            .When(x => x.ShoppingTripId.HasValue)
            .WithMessage("Shopping trip ID must be greater than zero.");
    }
}