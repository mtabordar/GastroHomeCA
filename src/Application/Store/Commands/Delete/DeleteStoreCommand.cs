namespace GastroHomeCA.Application.Store.Commands.Delete;


/// <summary>
/// Command to delete an existing store.
/// </summary>
public class DeleteStoreCommand : IRequest
{
    public int Id { get; init; }
}