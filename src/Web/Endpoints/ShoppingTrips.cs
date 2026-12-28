using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.ShoppingTrips.Commands.AddShoppingTripItem;
using GastroHomeCA.Application.ShoppingTrips.Commands.Create;
using GastroHomeCA.Application.ShoppingTrips.Commands.CreateFromReceipt;
using GastroHomeCA.Application.ShoppingTrips.Queries.GetShoppingTripById;
using GastroHomeCA.Application.ShoppingTrips.Queries.ListShoppingTrips;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GastroHomeCA.Web.Endpoints;

public class ShoppingTrips : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateShoppingTrip);
        groupBuilder.MapPost("from-receipt", CreateShoppingTripFromReceipt);
        groupBuilder.MapGet("", ListShoppingTrips);
        groupBuilder.MapGet("/{id:int}", GetShoppingTrip);
        groupBuilder.MapPost("/{id:int}/items", AddShoppingTripItem);
    }

    [EndpointSummary("Create a new shopping trip")]
    [EndpointDescription("Creates a shopping trip with an optional note and returns the ID of the created trip.")]
    public static async Task<Created<int>> CreateShoppingTrip(ISender sender, CreateShoppingTripCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/ShoppingTrips/{id}", id);
    }

    [EndpointSummary("Create a shopping trip from a receipt")]
    [EndpointDescription("Creates a shopping trip and adds every receipt line that fuzzy-matches a known product, ignoring lines that do not match. Records the paid price in each product's price history.")]
    public static async Task<CreateShoppingTripFromReceiptResultDto> CreateShoppingTripFromReceipt(ISender sender, CreateShoppingTripFromReceiptCommand command)
    {
        return await sender.Send(command);
    }

    [EndpointSummary("List all shopping trips")]
    [EndpointDescription("Returns all shopping trips with item count and total spent, most recent first.")]
    public static async Task<List<ShoppingTripSummaryDto>> ListShoppingTrips(ISender sender)
    {
        var query = new ListShoppingTripsQuery();
        return await sender.Send(query);
    }

    [EndpointSummary("Get a shopping trip by ID")]
    [EndpointDescription("Returns a shopping trip with all its purchased items.")]
    public static async Task<ShoppingTripDto> GetShoppingTrip(ISender sender, int id)
    {
        var query = new GetShoppingTripByIdQuery(id);
        return await sender.Send(query);
    }

    [EndpointSummary("Add a purchased item to a shopping trip")]
    [EndpointDescription("Adds a purchased product with quantity and price paid to the trip, and records the price in the product's price history.")]
    public static async Task<Created<int>> AddShoppingTripItem(ISender sender, int id, AddShoppingTripItemCommand command)
    {
        command = command with { ShoppingTripId = id };
        var itemId = await sender.Send(command);
        return TypedResults.Created($"/api/ShoppingTrips/{id}/items/{itemId}", itemId);
    }
}