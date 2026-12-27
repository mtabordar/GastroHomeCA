namespace GastroHomeCA.Application.ShoppingTrips.Queries.ListShoppingTrips;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;

public class ListShoppingTripsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<ListShoppingTripsQuery, List<ShoppingTripSummaryDto>>
{
    public async Task<List<ShoppingTripSummaryDto>> Handle(ListShoppingTripsQuery request, CancellationToken cancellationToken)
    {
        var trips = await context.ShoppingTrips
            .OrderByDescending(t => t.TripDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

        var tripIds = trips.Select(t => t.Id).ToList();

        var items = await context.ShoppingTripItems
            .Where(i => tripIds.Contains(i.ShoppingTripId))
            .ToListAsync(cancellationToken);

        var storeIds = trips.Select(t => t.StoreId).Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();

        var storeNames = await context.Stores
            .Where(s => storeIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        return trips.Select(t =>
        {
            var tripItems = items.Where(i => i.ShoppingTripId == t.Id).ToList();
            return new ShoppingTripSummaryDto
            {
                Id = t.Id,
                TripDate = t.TripDate,
                Note = t.Note,
                StoreId = t.StoreId,
                StoreName = t.StoreId.HasValue ? storeNames.GetValueOrDefault(t.StoreId.Value) : null,
                ItemCount = tripItems.Count,
                Total = tripItems.Sum(i => i.Quantity * i.PricePaid)
            };
        }).ToList();
    }
}