namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseSummary;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;

public class GetPurchaseSummaryQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPurchaseSummaryQuery, PurchaseSummaryDto>
{
    public async Task<PurchaseSummaryDto> Handle(GetPurchaseSummaryQuery request, CancellationToken cancellationToken)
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
            .ToListAsync(cancellationToken);

        var productIds = purchases.Select(p => p.item.ProductId).Distinct().ToList();

        var products = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p, cancellationToken);

        var frequencies = purchases
            .GroupBy(p => p.item.ProductId)
            .Select(g => new ProductPurchaseFrequencyDto
            {
                ProductId = g.Key,
                ProductName = products.GetValueOrDefault(g.Key)?.Name ?? "Unknown product",
                Category = products.GetValueOrDefault(g.Key)?.Category ?? string.Empty,
                TimesPurchased = g.Count(),
                TotalQuantity = g.Sum(p => p.item.Quantity),
                TotalSpent = g.Sum(p => p.item.Quantity * p.item.PricePaid),
                LastPurchasedDate = g.Max(p => p.trip.TripDate)
            })
            .OrderByDescending(f => f.TimesPurchased)
            .ThenByDescending(f => f.TotalSpent)
            .ToList();

        return new PurchaseSummaryDto
        {
            TripCount = purchases.Select(p => p.item.ShoppingTripId).Distinct().Count(),
            ItemCount = purchases.Count,
            ProductCount = purchases.Select(p => p.item.ProductId).Distinct().Count(),
            TotalSpent = purchases.Sum(p => p.item.Quantity * p.item.PricePaid),
            TopProducts = frequencies
        };
    }
}