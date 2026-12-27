namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for a shopping trip list entry with spending summary.
/// </summary>
public class ShoppingTripSummaryDto
{
    public int Id { get; init; }
    public DateTime TripDate { get; init; }
    public string? Note { get; init; }
    public int? StoreId { get; init; }
    public string? StoreName { get; init; }
    public int ItemCount { get; init; }
    public decimal Total { get; init; }
}