namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object with the purchase frequency of a single product.
/// </summary>
public class ProductPurchaseFrequencyDto
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int TimesPurchased { get; init; }
    public int TotalQuantity { get; init; }
    public decimal TotalSpent { get; init; }
    public DateTime? LastPurchasedDate { get; init; }
}