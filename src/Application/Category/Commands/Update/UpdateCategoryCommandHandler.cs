namespace GastroHomeCA.Application.Category.Commands.Update;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;

public class UpdateCategoryCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var existingCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (existingCategory == null)
        {
            throw new NotFoundException(request.Id);
        }

        var name = request.Name.Trim();

        var duplicate = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == name && c.Id != request.Id, cancellationToken);

        if (duplicate != null)
        {
            throw new CategoryAlreadyExistsException(name);
        }

        existingCategory.Update(name);
        await context.SaveChangesAsync(cancellationToken);
    }
}