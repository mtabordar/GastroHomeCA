using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Recommendations.Queries.GetRecommendations;

namespace GastroHomeCA.Web.Endpoints;

public class Recommendations : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("", GetRecommendations);
    }

    [EndpointSummary("Get intelligent purchase recommendations")]
    [EndpointDescription("Returns recommendations based on purchase history patterns: frequently purchased products, products overdue relative to their usual purchase interval, increasing quantity trends, current price drops, and products expected to run out soon.")]
    public static async Task<RecommendationsDto> GetRecommendations(ISender sender)
    {
        var query = new GetRecommendationsQuery();
        return await sender.Send(query);
    }
}