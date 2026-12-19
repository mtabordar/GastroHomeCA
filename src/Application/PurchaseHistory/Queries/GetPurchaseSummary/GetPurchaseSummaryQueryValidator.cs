namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseSummary;

using FluentValidation;

public class GetPurchaseSummaryQueryValidator : AbstractValidator<GetPurchaseSummaryQuery>
{
    public GetPurchaseSummaryQueryValidator()
    {
        RuleFor(x => x.From)
            .LessThanOrEqualTo(x => x.To)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("'From' date must be earlier than or equal to 'To' date.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue)
            .WithMessage("Product ID must be greater than zero.");
    }
}