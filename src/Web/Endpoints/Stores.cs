using GastroHomeCA.Application.Store.Commands.Create;
using GastroHomeCA.Application.Store.Commands.Delete;
using GastroHomeCA.Application.Store.Commands.Update;
using GastroHomeCA.Application.Store.Queries.GetStoreById;
using GastroHomeCA.Application.Store.Queries.ListStores;
using GastroHomeCA.Application.Common.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GastroHomeCA.Web.Endpoints;

public class Stores : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateStore);
        groupBuilder.MapPut(UpdateStore, "{id:int}");
        groupBuilder.MapDelete(DeleteStore, "{id:int}");
        groupBuilder.MapGet("/{id:int}", GetStore);
        groupBuilder.MapGet("", ListStores);
    }

    [EndpointSummary("Create a new Store")]
    [EndpointDescription("Creates a new store using the provided name and returns the ID of the created item.")]
    public static async Task<Created<int>> CreateStore(ISender sender, CreateStoreCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/Stores/{id}", id);
    }

    [EndpointSummary("Update an existing Store")]
    [EndpointDescription("Updates an existing store with the provided name.")]
    public static async Task<Results<NoContent, BadRequest>> UpdateStore(ISender sender, int id, UpdateStoreCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        await sender.Send(command);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a Store")]
    [EndpointDescription("Deletes a store by its ID. Fails if the store is used by one or more shopping trips.")]
    public static async Task<NoContent> DeleteStore(ISender sender, int id)
    {
        var command = new DeleteStoreCommand { Id = id };
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Get a Store by ID")]
    [EndpointDescription("Returns a store by its ID.")]
    public static async Task<StoreDto> GetStore(ISender sender, int id)
    {
        var query = new GetStoreByIdQuery(id);
        var store = await sender.Send(query);
        return store;
    }

    [EndpointSummary("List All Stores")]
    [EndpointDescription("Returns a list of all stores, ordered by name.")]
    public static async Task<List<StoreDto>> ListStores(ISender sender)
    {
        var query = new ListStoresQuery();
        var stores = await sender.Send(query);
        return stores;
    }
}