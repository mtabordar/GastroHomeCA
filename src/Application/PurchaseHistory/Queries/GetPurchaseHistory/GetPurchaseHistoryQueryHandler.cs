namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseHistory;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;

public class GetPurchaseHistoryQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPurchaseHistoryQuery, List<PurchaseHistoryEntryDto>>
{
    public async Task<List<PurchaseHistoryEntryDto>> Handle(GetPurchaseHistoryQuery request, CancellationToken cancellationToken)
    {
        var from = request.From?.Date;
        var to = request.To?.Date;

        var purchases = await context.ShoppingTripItems
            .Join(context.ShoppingTrips,
                item => item.ShoppingTripId,
                trip => trip.Id,
                (item, trip) => new { item, trip })
            .Where(p => !from.HasValue || p.trip.TripDate >= from.Value)
            .Where(p => !to.HasValue || p.trip.TripDate <= to.Value)
            .Where(p => !request.ProductId.HasValue || p.item.ProductId == request.ProductId.Value)
            .Where(p => !request.ShoppingTripId.HasValue || p.item.ShoppingTripId == request.ShoppingTripId.Value)
            .ToListAsync(cancellationToken);

        var productIds = purchases.Select(p => p.item.ProductId).Distinct().ToList();

        var products = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p, cancellationToken);

        return purchases
            .OrderByDescending(p => p.trip.TripDate)
            .ThenByDescending(p => p.item.Id)
            .Select(p =>
            {
                var product = products.GetValueOrDefault(p.item.ProductId);
                return new PurchaseHistoryEntryDto
                {
                    ShoppingTripItemId = p.item.Id,
                    ShoppingTripId = p.item.ShoppingTripId,
                    TripDate = p.trip.TripDate,
                    ProductId = p.item.ProductId,
                    ProductName = product?.Name ?? "Unknown product",
                    Category = product?.Category ?? string.Empty,
                    Quantity = p.item.Quantity,
                    PricePaid = p.item.PricePaid
                };
            })
            .ToList();
    }
}