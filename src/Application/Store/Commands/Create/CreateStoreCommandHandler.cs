namespace GastroHomeCA.Application.Store.Commands.Create;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class CreateStoreCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateStoreCommand, int>
{
    public async Task<int> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        var existingStore = await context.Stores
            .FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

        if (existingStore != null)
        {
            throw new StoreAlreadyExistsException(name);
        }

        var store = new Store();
        store.Create(name);
        context.Stores.Add(store);
        await context.SaveChangesAsync(cancellationToken);

        return store.Id;
    }
}