namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for creating a new shopping list.
/// </summary>
public class CreateShoppingListDto
{
    public string Name { get; init; } = string.Empty;
}