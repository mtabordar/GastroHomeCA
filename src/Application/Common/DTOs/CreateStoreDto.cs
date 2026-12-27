namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for creating a new store.
/// </summary>
public class CreateStoreDto
{
    public string Name { get; init; } = string.Empty;
}