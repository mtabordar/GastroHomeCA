namespace GastroHomeCA.Application.PriceHistory.Queries.GetPriceHistoryByProductId;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve the price history of a product, most recent first.
/// </summary>
public record GetPriceHistoryByProductIdQuery(int ProductId) : IRequest<List<PriceHistoryDto>>;