namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for an item on a shopping list.
/// </summary>
public class ShoppingListItemDto
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public string? Note { get; init; }
    public bool IsPurchased { get; init; }
}