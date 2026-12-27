namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for reading a shopping trip with its items.
/// </summary>
public class ShoppingTripDto
{
    public int Id { get; init; }
    public DateTime TripDate { get; init; }
    public string? Note { get; init; }
    public int? StoreId { get; init; }
    public string? StoreName { get; init; }
    public IReadOnlyList<ShoppingTripItemDto> Items { get; init; } = [];
    public decimal Total => Items.Sum(i => i.Subtotal);
}