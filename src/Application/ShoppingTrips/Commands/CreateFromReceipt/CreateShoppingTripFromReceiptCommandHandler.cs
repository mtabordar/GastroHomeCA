namespace GastroHomeCA.Application.ShoppingTrips.Commands.CreateFromReceipt;

using GastroHomeCA.Application.Common;
using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class CreateShoppingTripFromReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateShoppingTripFromReceiptCommand, CreateShoppingTripFromReceiptResultDto>
{
    public async Task<CreateShoppingTripFromReceiptResultDto> Handle(CreateShoppingTripFromReceiptCommand request, CancellationToken cancellationToken)
    {
        if (request.StoreId.HasValue)
        {
            var storeExists = await context.Stores
                .AnyAsync(s => s.Id == request.StoreId.Value, cancellationToken);

            if (!storeExists)
            {
                throw new NotFoundException(request.StoreId.Value);
            }
        }

        var products = await context.Products
            .Select(p => new { p.Id, p.Name })
            .ToListAsync(cancellationToken);

        var trip = new ShoppingTrip();
        trip.Create(DateTime.UtcNow.Date, string.IsNullOrWhiteSpace(request.Note) ? "Receipt import" : request.Note.Trim(), request.StoreId);
        context.ShoppingTrips.Add(trip);
        await context.SaveChangesAsync(cancellationToken);

        var newItems = new List<(ShoppingTripItem Item, int ProductId, string ProductName, int Quantity, decimal PricePaid)>();
        var skippedItems = new List<string>();

        foreach (var line in request.Items)
        {
            var match = ProductNameMatcher.BestMatch(
                line.Name,
                products.Select(p => (p.Id, p.Name)));

            if (match is null)
            {
                skippedItems.Add(line.Name.Trim());
                continue;
            }

            var item = new ShoppingTripItem();
            item.Create(trip.Id, match.Value.Id, line.Quantity, line.PricePaid);
            context.ShoppingTripItems.Add(item);

            var priceHistory = new PriceHistory();
            priceHistory.Record(match.Value.Id, line.PricePaid, DateTime.UtcNow.Date);
            context.PriceHistories.Add(priceHistory);

            newItems.Add((item, match.Value.Id, match.Value.Name, line.Quantity, line.PricePaid));
        }

        await context.SaveChangesAsync(cancellationToken);

        return new CreateShoppingTripFromReceiptResultDto
        {
            TripId = trip.Id,
            AddedItems = newItems
                .Select(n => new ShoppingTripItemDto
                {
                    Id = n.Item.Id,
                    ProductId = n.ProductId,
                    ProductName = n.ProductName,
                    Quantity = n.Quantity,
                    PricePaid = n.PricePaid
                })
                .ToList(),
            SkippedItems = skippedItems
        };
    }
}