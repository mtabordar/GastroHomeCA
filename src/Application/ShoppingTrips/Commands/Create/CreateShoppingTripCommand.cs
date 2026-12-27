namespace GastroHomeCA.Application.ShoppingTrips.Commands.Create;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Command to create a new shopping trip.
/// </summary>
public record CreateShoppingTripCommand : IRequest<int>
{
    public DateTime TripDate { get; init; }
    public string? Note { get; init; }
    public int? StoreId { get; init; }
}