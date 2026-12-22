namespace GastroHomeCA.Application.ShoppingLists.Commands.SetShoppingListItemPurchased;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class SetShoppingListItemPurchasedCommandHandler(IApplicationDbContext context)
    : IRequestHandler<SetShoppingListItemPurchasedCommand>
{
    public async Task Handle(SetShoppingListItemPurchasedCommand request, CancellationToken cancellationToken)
    {
        var item = await context.ShoppingListItems
            .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

        if (item == null)
        {
            throw new NotFoundException(request.Id);
        }

        item.SetPurchased(request.IsPurchased);

        await context.SaveChangesAsync(cancellationToken);
    }
}