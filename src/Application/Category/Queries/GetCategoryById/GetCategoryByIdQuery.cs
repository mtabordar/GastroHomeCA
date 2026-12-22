namespace GastroHomeCA.Application.Category.Queries.GetCategoryById;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve a category by its ID.
/// </summary>
public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto>;