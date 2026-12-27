namespace GastroHomeCA.Application.ShoppingTrips.Queries.GetShoppingTripById;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

public class GetShoppingTripByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetShoppingTripByIdQuery, ShoppingTripDto>
{
    public async Task<ShoppingTripDto> Handle(GetShoppingTripByIdQuery request, CancellationToken cancellationToken)
    {
        var trip = await context.ShoppingTrips
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (trip == null)
        {
            throw new NotFoundException(request.Id);
        }

        var items = await context.ShoppingTripItems
            .Where(i => i.ShoppingTripId == trip.Id)
            .ToListAsync(cancellationToken);

        var productIds = items.Select(i => i.ProductId).Distinct().ToList();

        var productNames = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);

        string? storeName = null;
        if (trip.StoreId.HasValue)
        {
            storeName = await context.Stores
                .Where(s => s.Id == trip.StoreId.Value)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var itemDtos = items
            .OrderBy(i => i.Id)
            .Select(i => new ShoppingTripItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = productNames.GetValueOrDefault(i.ProductId, "Unknown product"),
                Quantity = i.Quantity,
                PricePaid = i.PricePaid
            })
            .ToList();

        return new ShoppingTripDto
        {
            Id = trip.Id,
            TripDate = trip.TripDate,
            Note = trip.Note,
            StoreId = trip.StoreId,
            StoreName = storeName,
            Items = itemDtos
        };
    }
}