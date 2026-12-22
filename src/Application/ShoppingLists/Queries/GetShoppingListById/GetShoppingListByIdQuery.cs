namespace GastroHomeCA.Application.ShoppingLists.Queries.GetShoppingListById;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve a shopping list by its ID, including its items.
/// </summary>
public record GetShoppingListByIdQuery(int Id) : IRequest<ShoppingListDto>;