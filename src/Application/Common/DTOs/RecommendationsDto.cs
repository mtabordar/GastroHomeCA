namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object with intelligent purchase recommendations grouped by type.
/// </summary>
public class RecommendationsDto
{
    /// <summary>Most frequently purchased products, most frequent first.</summary>
    public IReadOnlyList<ProductRecommendationDto> FrequentProducts { get; init; } = [];

    /// <summary>Products not purchased for longer than their usual interval.</summary>
    public IReadOnlyList<ProductRecommendationDto> OverdueProducts { get; init; } = [];

    /// <summary>Products with an increasing average quantity across recent purchases.</summary>
    public IReadOnlyList<ProductRecommendationDto> QuantityTrends { get; init; } = [];

    /// <summary>Products whose current price is lower than the last recorded price.</summary>
    public IReadOnlyList<ProductRecommendationDto> PriceDrops { get; init; } = [];

    /// <summary>Products expected to run out soon based on their usual consumption pace.</summary>
    public IReadOnlyList<ProductRecommendationDto> RunningOutSoon { get; init; } = [];
}