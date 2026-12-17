namespace GastroHomeCA.Application.ShoppingTrips.Commands.AddShoppingTripItem;

/// <summary>
/// Command to add a purchased product to a shopping trip.
/// </summary>
public record AddShoppingTripItemCommand : IRequest<int>
{
    public int ShoppingTripId { get; init; }
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal PricePaid { get; init; }
}