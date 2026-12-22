namespace GastroHomeCA.Application.ShoppingLists.Commands.AddShoppingListItem;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class AddShoppingListItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<AddShoppingListItemCommand, int>
{
    public async Task<int> Handle(AddShoppingListItemCommand request, CancellationToken cancellationToken)
    {
        var listExists = await context.ShoppingLists
            .AnyAsync(l => l.Id == request.ShoppingListId, cancellationToken);

        if (!listExists)
        {
            throw new NotFoundException(request.ShoppingListId);
        }

        var productExists = await context.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);

        if (!productExists)
        {
            throw new NotFoundException(request.ProductId);
        }

        var item = new ShoppingListItem();
        item.Create(request.ShoppingListId, request.ProductId, request.Quantity, request.Note);
        context.ShoppingListItems.Add(item);

        await context.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}