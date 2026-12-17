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

        return trips.Select(t =>
        {
            var tripItems = items.Where(i => i.ShoppingTripId == t.Id).ToList();
            return new ShoppingTripSummaryDto
            {
                Id = t.Id,
                TripDate = t.TripDate,
                Note = t.Note,
                ItemCount = tripItems.Count,
                Total = tripItems.Sum(i => i.Quantity * i.PricePaid)
            };
        }).ToList();
    }
}