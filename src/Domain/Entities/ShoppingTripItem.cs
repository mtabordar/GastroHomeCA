namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a product purchased during a shopping trip.
/// </summary>
public class ShoppingTripItem : BaseEntity
{
    public int ShoppingTripId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal PricePaid { get; private set; }

    /// <summary>
    /// Creates a new shopping trip item.
    /// </summary>
    public void Create(int shoppingTripId, int productId, int quantity, decimal pricePaid)
    {
        if (shoppingTripId <= 0) throw new ArgumentException("Shopping trip ID must be greater than zero.", nameof(shoppingTripId));
        if (productId <= 0) throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        if (pricePaid < 0m) throw new ArgumentException("Price paid cannot be negative.", nameof(pricePaid));

        ShoppingTripId = shoppingTripId;
        ProductId = productId;
        Quantity = quantity;
        PricePaid = pricePaid;
    }
}