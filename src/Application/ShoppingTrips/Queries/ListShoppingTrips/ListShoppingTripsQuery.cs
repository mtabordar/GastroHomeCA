namespace GastroHomeCA.Application.ShoppingTrips.Queries.ListShoppingTrips;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to list all shopping trips with a spending summary, most recent first.
/// </summary>
public record ListShoppingTripsQuery : IRequest<List<ShoppingTripSummaryDto>>;