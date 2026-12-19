namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseSummary;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve aggregated purchase totals and per-product purchase frequency
/// for purchases matching optional filters by date range and product.
/// </summary>
public record GetPurchaseSummaryQuery(
    DateTime? From = null,
    DateTime? To = null,
    int? ProductId = null) : IRequest<PurchaseSummaryDto>;