namespace GastroHomeCA.Application.Store.Commands.Create;


/// <summary>
/// Command to create a new store.
/// </summary>
public class CreateStoreCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
}