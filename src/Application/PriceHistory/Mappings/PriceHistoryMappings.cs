namespace GastroHomeCA.Application.PriceHistory.Mappings;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Domain.Entities;

/// <summary>
/// Maps between PriceHistory entities and DTOs.
/// </summary>
public static class PriceHistoryMappings
{
    public static PriceHistoryDto ToPriceHistoryDto(PriceHistory priceHistory) => new()
    {
        Id = priceHistory.Id,
        ProductId = priceHistory.ProductId,
        Price = priceHistory.Price,
        RecordedDate = priceHistory.RecordedDate
    };
}