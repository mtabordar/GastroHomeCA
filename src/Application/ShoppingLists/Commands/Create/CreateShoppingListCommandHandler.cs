namespace GastroHomeCA.Application.ShoppingLists.Commands.Create;

using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class CreateShoppingListCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateShoppingListCommand, int>
{
    public async Task<int> Handle(CreateShoppingListCommand request, CancellationToken cancellationToken)
    {
        var list = new ShoppingList();
        list.Create(request.Name);

        context.ShoppingLists.Add(list);
        await context.SaveChangesAsync(cancellationToken);

        return list.Id;
    }
}