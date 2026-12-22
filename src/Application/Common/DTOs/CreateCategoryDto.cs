namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for creating a new category.
/// </summary>
public class CreateCategoryDto
{
    public string Name { get; init; } = string.Empty;
}