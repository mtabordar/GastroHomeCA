namespace GastroHomeCA.Application.Category.Commands.Delete;

using FluentValidation.Results;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class DeleteCategoryCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category == null)
        {
            throw new NotFoundException(request.Id);
        }

        var inUse = await context.Products
            .AnyAsync(p => p.Category == category.Name, cancellationToken);

        if (inUse)
        {
            throw new ValidationException(
            [
                new ValidationFailure("Name", $"Category '{category.Name}' is used by one or more products and cannot be deleted.")
            ]);
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
    }
}