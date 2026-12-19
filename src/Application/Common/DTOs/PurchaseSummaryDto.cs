namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object with aggregated purchase totals and per-product frequencies
/// for a filtered set of purchases.
/// </summary>
public class PurchaseSummaryDto
{
    public int TripCount { get; init; }
    public int ItemCount { get; init; }
    public int ProductCount { get; init; }
    public decimal TotalSpent { get; init; }
    public IReadOnlyList<ProductPurchaseFrequencyDto> TopProducts { get; init; } = [];
}