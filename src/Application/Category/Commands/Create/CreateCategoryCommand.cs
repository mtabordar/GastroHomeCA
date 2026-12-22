namespace GastroHomeCA.Application.Category.Commands.Create;


/// <summary>
/// Command to create a new category.
/// </summary>
public class CreateCategoryCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
}