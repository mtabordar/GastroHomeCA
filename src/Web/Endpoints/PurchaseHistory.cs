using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseHistory;
using GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseSummary;

namespace GastroHomeCA.Web.Endpoints;

public class PurchaseHistory : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("", GetPurchaseHistory);
        groupBuilder.MapGet("/summary", GetPurchaseSummary);
    }

    [EndpointSummary("Get the purchase history")]
    [EndpointDescription("Returns all purchases recorded during shopping trips, most recent first, with optional filters by date range, product, and shopping trip.")]
    public static async Task<List<PurchaseHistoryEntryDto>> GetPurchaseHistory(
        ISender sender,
        DateTime? from = null,
        DateTime? to = null,
        int? productId = null,
        int? tripId = null)
    {
        var query = new GetPurchaseHistoryQuery(from, to, productId, tripId);
        return await sender.Send(query);
    }

    [EndpointSummary("Get a purchase summary")]
    [EndpointDescription("Returns aggregated totals (trips, items, products, total spent) and per-product purchase frequency for purchases matching the optional date range and product filters.")]
    public static async Task<PurchaseSummaryDto> GetPurchaseSummary(
        ISender sender,
        DateTime? from = null,
        DateTime? to = null,
        int? productId = null)
    {
        var query = new GetPurchaseSummaryQuery(from, to, productId);
        return await sender.Send(query);
    }
}