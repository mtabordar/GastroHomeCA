namespace GastroHomeCA.Application.ShoppingTrips.Commands.AddShoppingTripItem;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class AddShoppingTripItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<AddShoppingTripItemCommand, int>
{
    public async Task<int> Handle(AddShoppingTripItemCommand request, CancellationToken cancellationToken)
    {
        var tripExists = await context.ShoppingTrips
            .AnyAsync(t => t.Id == request.ShoppingTripId, cancellationToken);

        if (!tripExists)
        {
            throw new NotFoundException(request.ShoppingTripId);
        }

        var productExists = await context.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);

        if (!productExists)
        {
            throw new NotFoundException(request.ProductId);
        }

        var item = new ShoppingTripItem();
        item.Create(request.ShoppingTripId, request.ProductId, request.Quantity, request.PricePaid);
        context.ShoppingTripItems.Add(item);

        var priceHistory = new PriceHistory();
        priceHistory.Record(request.ProductId, request.PricePaid, DateTime.UtcNow.Date);
        context.PriceHistories.Add(priceHistory);

        await context.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}