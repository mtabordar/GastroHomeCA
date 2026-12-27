namespace GastroHomeCA.Application.Store.Commands.Delete;

using FluentValidation.Results;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class DeleteStoreCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteStoreCommand>
{
    public async Task Handle(DeleteStoreCommand request, CancellationToken cancellationToken)
    {
        var store = await context.Stores
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (store == null)
        {
            throw new NotFoundException(request.Id);
        }

        var inUse = await context.ShoppingTrips
            .AnyAsync(t => t.StoreId == store.Id, cancellationToken);

        if (inUse)
        {
            throw new ValidationException(
            [
                new ValidationFailure("Name", $"Store '{store.Name}' is used by one or more shopping trips and cannot be deleted.")
            ]);
        }

        context.Stores.Remove(store);
        await context.SaveChangesAsync(cancellationToken);
    }
}