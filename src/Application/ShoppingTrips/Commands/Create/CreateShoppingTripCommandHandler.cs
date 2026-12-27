namespace GastroHomeCA.Application.ShoppingTrips.Commands.Create;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class CreateShoppingTripCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateShoppingTripCommand, int>
{
    public async Task<int> Handle(CreateShoppingTripCommand request, CancellationToken cancellationToken)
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

        var trip = new ShoppingTrip();
        trip.Create(request.TripDate, request.Note, request.StoreId);

        context.ShoppingTrips.Add(trip);
        await context.SaveChangesAsync(cancellationToken);

        return trip.Id;
    }
}