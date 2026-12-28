namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Result of importing a receipt: the created trip, its added items and the receipt lines
/// that could not be matched to any known product.
/// </summary>
public class CreateShoppingTripFromReceiptResultDto
{
    public int TripId { get; init; }
    public IReadOnlyList<ShoppingTripItemDto> AddedItems { get; init; } = [];
    public IReadOnlyList<string> SkippedItems { get; init; } = [];
}