namespace GastroHomeCA.Application.Store.Queries.GetStoreById;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve a store by its ID.
/// </summary>
public record GetStoreByIdQuery(int Id) : IRequest<StoreDto>;