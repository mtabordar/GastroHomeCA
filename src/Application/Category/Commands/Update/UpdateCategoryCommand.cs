namespace GastroHomeCA.Application.Category.Commands.Update;


/// <summary>
/// Command to update an existing category.
/// </summary>
public class UpdateCategoryCommand : IRequest
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;
}