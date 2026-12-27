namespace GastroHomeCA.Application.Store.Commands.Update;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class UpdateStoreCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateStoreCommand>
{
    public async Task Handle(UpdateStoreCommand request, CancellationToken cancellationToken)
    {
        var existingStore = await context.Stores
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (existingStore == null)
        {
            throw new NotFoundException(request.Id);
        }

        var name = request.Name.Trim();

        var duplicate = await context.Stores
            .FirstOrDefaultAsync(c => c.Name == name && c.Id != request.Id, cancellationToken);

        if (duplicate != null)
        {
            throw new StoreAlreadyExistsException(name);
        }

        existingStore.Update(name);
        await context.SaveChangesAsync(cancellationToken);
    }
}