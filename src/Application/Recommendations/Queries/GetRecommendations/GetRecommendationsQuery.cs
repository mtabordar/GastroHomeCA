namespace GastroHomeCA.Application.Recommendations.Queries.GetRecommendations;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve intelligent purchase recommendations based on purchase
/// history patterns (frequency, overdue items, quantity trends, price drops,
/// and products expected to run out soon).
/// </summary>
public record GetRecommendationsQuery : IRequest<RecommendationsDto>;