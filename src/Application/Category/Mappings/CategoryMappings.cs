namespace GastroHomeCA.Application.Category.Mappings;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Domain.Entities;

/// <summary>
/// Maps between Category entities and DTOs.
/// </summary>
public static class CategoryMappings
{
    public static CreateCategoryDto ToCreateCategoryDto(Category category) => new()
    {
        Name = category.Name
    };

    public static CategoryDto ToCategoryDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        CreatedDate = category.CreatedDate,
        LastUpdatedDate = category.LastUpdatedDate
    };
}