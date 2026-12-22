namespace GastroHomeCA.Application.ShoppingLists.Queries.ListShoppingLists;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to list all shopping lists with a purchase progress summary, most recent first.
/// </summary>
public record ListShoppingListsQuery : IRequest<List<ShoppingListSummaryDto>>;