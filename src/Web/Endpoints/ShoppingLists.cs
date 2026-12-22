using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.ShoppingLists.Commands.AddShoppingListItem;
using GastroHomeCA.Application.ShoppingLists.Commands.Create;
using GastroHomeCA.Application.ShoppingLists.Commands.SetShoppingListItemPurchased;
using GastroHomeCA.Application.ShoppingLists.Queries.GetShoppingListById;
using GastroHomeCA.Application.ShoppingLists.Queries.ListShoppingLists;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GastroHomeCA.Web.Endpoints;

public class ShoppingLists : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateShoppingList);
        groupBuilder.MapGet("", ListShoppingLists);
        groupBuilder.MapGet("/{id:int}", GetShoppingList);
        groupBuilder.MapPost("/{id:int}/items", AddShoppingListItem);
        groupBuilder.MapPut("/items/{itemId:int}/purchased", SetShoppingListItemPurchased);
    }

    [EndpointSummary("Create a new shopping list")]
    [EndpointDescription("Creates a shopping list with a name and returns the ID of the created list.")]
    public static async Task<Created<int>> CreateShoppingList(ISender sender, CreateShoppingListCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/ShoppingLists/{id}", id);
    }

    [EndpointSummary("List all shopping lists")]
    [EndpointDescription("Returns all shopping lists with item and purchased counts, most recent first.")]
    public static async Task<List<ShoppingListSummaryDto>> ListShoppingLists(ISender sender)
    {
        var query = new ListShoppingListsQuery();
        return await sender.Send(query);
    }

    [EndpointSummary("Get a shopping list by ID")]
    [EndpointDescription("Returns a shopping list with all its items.")]
    public static async Task<ShoppingListDto> GetShoppingList(ISender sender, int id)
    {
        var query = new GetShoppingListByIdQuery(id);
        return await sender.Send(query);
    }

    [EndpointSummary("Add an item to a shopping list")]
    [EndpointDescription("Adds a product to the shopping list with quantity and an optional note.")]
    public static async Task<Created<int>> AddShoppingListItem(ISender sender, int id, AddShoppingListItemCommand command)
    {
        command = command with { ShoppingListId = id };
        var itemId = await sender.Send(command);
        return TypedResults.Created($"/api/ShoppingLists/{id}/items/{itemId}", itemId);
    }

    [EndpointSummary("Mark or unmark a shopping list item as purchased")]
    [EndpointDescription("Sets the purchased state of a shopping list item.")]
    public static async Task<Ok> SetShoppingListItemPurchased(ISender sender, int itemId, SetShoppingListItemPurchasedCommand command)
    {
        command = command with { Id = itemId };
        await sender.Send(command);
        return TypedResults.Ok();
    }
}