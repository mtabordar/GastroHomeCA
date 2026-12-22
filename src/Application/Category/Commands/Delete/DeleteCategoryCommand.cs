namespace GastroHomeCA.Application.Category.Commands.Delete;


/// <summary>
/// Command to delete an existing category.
/// </summary>
public class DeleteCategoryCommand : IRequest
{
    public int Id { get; init; }
}