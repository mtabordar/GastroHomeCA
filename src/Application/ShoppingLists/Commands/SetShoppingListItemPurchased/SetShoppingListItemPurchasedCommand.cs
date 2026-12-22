namespace GastroHomeCA.Application.ShoppingLists.Commands.SetShoppingListItemPurchased;

/// <summary>
/// Command to mark or unmark a shopping list item as purchased.
/// </summary>
public record SetShoppingListItemPurchasedCommand : IRequest
{
    public int Id { get; init; }
    public bool IsPurchased { get; init; }
}