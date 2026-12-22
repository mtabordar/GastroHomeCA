namespace GastroHomeCA.Application.ShoppingLists.Commands.AddShoppingListItem;

/// <summary>
/// Command to add a product to a shopping list.
/// </summary>
public record AddShoppingListItemCommand : IRequest<int>
{
    public int ShoppingListId { get; init; }
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public string? Note { get; init; }
}