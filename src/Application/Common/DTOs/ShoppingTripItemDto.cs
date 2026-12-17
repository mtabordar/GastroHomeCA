namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for an item purchased during a shopping trip.
/// </summary>
public class ShoppingTripItemDto
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal PricePaid { get; init; }
    public decimal Subtotal => Quantity * PricePaid;
}