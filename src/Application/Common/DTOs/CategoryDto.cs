namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for reading a category entity.
/// </summary>
public class CategoryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedDate { get; init; }
    public DateTime LastUpdatedDate { get; init; }
}