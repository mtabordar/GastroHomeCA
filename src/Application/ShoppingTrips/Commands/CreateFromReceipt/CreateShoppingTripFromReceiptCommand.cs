namespace GastroHomeCA.Application.ShoppingTrips.Commands.CreateFromReceipt;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Command to create a shopping trip from the line items extracted from a receipt image.
/// Lines that do not match a known product are ignored.
/// </summary>
public record CreateShoppingTripFromReceiptCommand : IRequest<CreateShoppingTripFromReceiptResultDto>
{
    public IReadOnlyList<ReceiptLineDto> Items { get; init; } = [];
    public string? Note { get; init; }
    public int? StoreId { get; init; }
}