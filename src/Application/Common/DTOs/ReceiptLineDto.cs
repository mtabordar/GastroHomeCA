namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// A single line item extracted from a receipt image.
/// </summary>
public class ReceiptLineDto
{
    public string Name { get; init; } = string.Empty;
    public int Quantity { get; init; } = 1;
    public decimal PricePaid { get; init; }
}