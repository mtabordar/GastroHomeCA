namespace GastroHomeCA.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when a category name is already in use.
/// </summary>
public class CategoryAlreadyExistsException(string name) : Exception($"A category named '{name}' already exists.")
{
    public string Name { get; } = name;
}