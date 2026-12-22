namespace GastroHomeCA.Application.ShoppingLists.Commands.Create;

/// <summary>
/// Command to create a new shopping list.
/// </summary>
public record CreateShoppingListCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
}