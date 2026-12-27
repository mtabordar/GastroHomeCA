namespace GastroHomeCA.Application.Store.Mappings;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Domain.Entities;

/// <summary>
/// Maps between Store entities and DTOs.
/// </summary>
public static class StoreMappings
{
    public static CreateStoreDto ToCreateStoreDto(Store store) => new()
    {
        Name = store.Name
    };

    public static StoreDto ToStoreDto(Store store) => new()
    {
        Id = store.Id,
        Name = store.Name,
        CreatedDate = store.CreatedDate,
        LastUpdatedDate = store.LastUpdatedDate
    };
}