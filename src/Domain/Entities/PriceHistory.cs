namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a recorded price for a product at a specific point in time.
/// </summary>
public class PriceHistory : BaseEntity
{
    public int ProductId { get; private set; }

    public decimal Price { get; private set; }

    public DateTime RecordedDate { get; private set; }

    /// <summary>
    /// Records a new price for a product.
    /// </summary>
    public void Record(int productId, decimal price, DateTime recordedDate)
    {
        if (productId <= 0) throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        if (price < 0m) throw new ArgumentException("Price cannot be negative.", nameof(price));

        ProductId = productId;
        Price = price;
        RecordedDate = recordedDate;
    }
}