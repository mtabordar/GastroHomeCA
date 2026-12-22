namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for a shopping list entry with purchase progress summary.
/// </summary>
public class ShoppingListSummaryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedDate { get; init; }
    public int ItemCount { get; init; }
    public int PurchasedCount { get; init; }
}