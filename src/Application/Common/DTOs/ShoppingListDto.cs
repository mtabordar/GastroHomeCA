namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for reading a shopping list with its items.
/// </summary>
public class ShoppingListDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedDate { get; init; }
    public IReadOnlyList<ShoppingListItemDto> Items { get; init; } = [];
    public int ItemCount => Items.Count;
    public int PurchasedCount => Items.Count(i => i.IsPurchased);
}