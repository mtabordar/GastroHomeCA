namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for a single purchase recorded during a shopping trip.
/// </summary>
public class PurchaseHistoryEntryDto
{
    public int ShoppingTripItemId { get; init; }
    public int ShoppingTripId { get; init; }
    public DateTime TripDate { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal PricePaid { get; init; }
    public decimal Subtotal => Quantity * PricePaid;
}