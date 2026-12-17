namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for a recorded price of a product.
/// </summary>
public class PriceHistoryDto
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public decimal Price { get; init; }
    public DateTime RecordedDate { get; init; }
}