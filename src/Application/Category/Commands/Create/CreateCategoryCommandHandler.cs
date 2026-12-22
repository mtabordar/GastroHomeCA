namespace GastroHomeCA.Application.Category.Commands.Create;

using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;

public class CreateCategoryCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateCategoryCommand, int>
{
    public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        var existingCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == name, cancellationToken);

        if (existingCategory != null)
        {
            throw new CategoryAlreadyExistsException(name);
        }

        var category = new Category();
        category.Create(name);
        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}