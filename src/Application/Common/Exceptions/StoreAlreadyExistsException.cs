namespace GastroHomeCA.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when a store name is already in use.
/// </summary>
public class StoreAlreadyExistsException(string name) : Exception($"A store named '{name}' already exists.")
{
    public string Name { get; } = name;
}