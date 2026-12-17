using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.PriceHistory.Queries.GetPriceHistoryByProductId;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GastroHomeCA.Web.Endpoints;

public class PriceHistory : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/{productId:int}", GetPriceHistory);
    }

    [EndpointSummary("Get the price history of a Product")]
    [EndpointDescription("Returns all recorded prices for the given product, most recent first.")]
    public static async Task<List<PriceHistoryDto>> GetPriceHistory(ISender sender, int productId)
    {
        var query = new GetPriceHistoryByProductIdQuery(productId);
        return await sender.Send(query);
    }
}