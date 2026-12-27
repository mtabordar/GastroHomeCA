namespace GastroHomeCA.Application.Store.Commands.Update;


/// <summary>
/// Command to update an existing store.
/// </summary>
public class UpdateStoreCommand : IRequest
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;
}