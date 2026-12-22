namespace GastroHomeCA.Application.Category.Queries.ListCategories;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Application.Category.Mappings;

/// <summary>
/// Handler to retrieve all categories.
/// </summary>
public class ListCategoriesQueryHandler(IApplicationDbContext context) : IRequestHandler<ListCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return categories.Select(CategoryMappings.ToCategoryDto).ToList();
    }
}