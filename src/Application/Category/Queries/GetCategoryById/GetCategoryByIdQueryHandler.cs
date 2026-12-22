namespace GastroHomeCA.Application.Category.Queries.GetCategoryById;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Application.Category.Mappings;

public class GetCategoryByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category == null)
        {
            throw new NotFoundException(request.Id);
        }

        return CategoryMappings.ToCategoryDto(category);
    }
}