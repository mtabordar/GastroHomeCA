namespace GastroHomeCA.Application.PurchaseHistory.Queries.GetPurchaseHistory;

using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve the purchase history with optional filters by date range,
/// product, and shopping trip, most recent first.
/// </summary>
public record GetPurchaseHistoryQuery(
    DateTime? From = null,
    DateTime? To = null,
    int? ProductId = null,
    int? ShoppingTripId = null) : IRequest<List<PurchaseHistoryEntryDto>>;