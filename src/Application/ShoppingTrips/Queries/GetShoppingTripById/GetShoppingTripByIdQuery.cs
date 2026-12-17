namespace GastroHomeCA.Application.ShoppingTrips.Queries.GetShoppingTripById;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve a shopping trip by its ID, including its items.
/// </summary>
public record GetShoppingTripByIdQuery(int Id) : IRequest<ShoppingTripDto>;