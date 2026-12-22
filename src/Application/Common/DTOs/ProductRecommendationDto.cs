namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object with the purchase pattern data behind a single product
/// recommendation. Fields are populated depending on the recommendation type.
/// </summary>
public class ProductRecommendationDto
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int TimesPurchased { get; init; }
    public decimal TotalQuantity { get; init; }
    public DateTime? LastPurchasedDate { get; init; }
    public int DaysSinceLastPurchase { get; init; }
    public decimal AverageIntervalDays { get; init; }
    public decimal AverageQuantityPerPurchase { get; init; }
    public decimal RecentAverageQuantity { get; init; }
    public decimal CurrentPrice { get; init; }
    public decimal PreviousPrice { get; init; }
}