namespace GastroHomeCA.Application.ShoppingLists.Queries.GetShoppingListById;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class GetShoppingListByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetShoppingListByIdQuery, ShoppingListDto>
{
    public async Task<ShoppingListDto> Handle(GetShoppingListByIdQuery request, CancellationToken cancellationToken)
    {
        var list = await context.ShoppingLists
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (list == null)
        {
            throw new NotFoundException(request.Id);
        }

        var items = await context.ShoppingListItems
            .Where(i => i.ShoppingListId == list.Id)
            .ToListAsync(cancellationToken);

        var productIds = items.Select(i => i.ProductId).Distinct().ToList();

        var productNames = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);

        var itemDtos = items
            .OrderBy(i => i.Id)
            .Select(i => new ShoppingListItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = productNames.GetValueOrDefault(i.ProductId, "Unknown product"),
                Quantity = i.Quantity,
                Note = i.Note,
                IsPurchased = i.IsPurchased
            })
            .ToList();

        return new ShoppingListDto
        {
            Id = list.Id,
            Name = list.Name,
            CreatedDate = list.CreatedDate,
            Items = itemDtos
        };
    }
}