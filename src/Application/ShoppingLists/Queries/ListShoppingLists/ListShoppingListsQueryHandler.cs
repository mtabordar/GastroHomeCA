namespace GastroHomeCA.Application.ShoppingLists.Queries.ListShoppingLists;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;

public class ListShoppingListsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<ListShoppingListsQuery, List<ShoppingListSummaryDto>>
{
    public async Task<List<ShoppingListSummaryDto>> Handle(ListShoppingListsQuery request, CancellationToken cancellationToken)
    {
        var lists = await context.ShoppingLists
            .OrderByDescending(l => l.CreatedDate)
            .ThenByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        var listIds = lists.Select(l => l.Id).ToList();

        var items = await context.ShoppingListItems
            .Where(i => listIds.Contains(i.ShoppingListId))
            .ToListAsync(cancellationToken);

        return lists.Select(l =>
        {
            var listItems = items.Where(i => i.ShoppingListId == l.Id).ToList();
            return new ShoppingListSummaryDto
            {
                Id = l.Id,
                Name = l.Name,
                CreatedDate = l.CreatedDate,
                ItemCount = listItems.Count,
                PurchasedCount = listItems.Count(i => i.IsPurchased)
            };
        }).ToList();
    }
}