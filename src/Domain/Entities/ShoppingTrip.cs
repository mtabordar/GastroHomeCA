namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a shopping trip (visita a la tienda) with its purchased items.
/// </summary>
public class ShoppingTrip : BaseEntity
{
    public DateTime TripDate { get; private set; }

    public string? Note { get; private set; }

    public int? StoreId { get; private set; }

    /// <summary>
    /// Creates a new shopping trip.
    /// </summary>
    public void Create(DateTime tripDate, string? note = null, int? storeId = null)
    {
        if (tripDate == default) throw new ArgumentException("Trip date is required.", nameof(tripDate));

        TripDate = tripDate.Date;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        StoreId = storeId;
    }

    /// <summary>
    /// Creates a new item for this trip.
    /// </summary>
    public ShoppingTripItem AddItem(int productId, int quantity, decimal pricePaid)
    {
        if (productId <= 0) throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        if (pricePaid < 0m) throw new ArgumentException("Price paid cannot be negative.", nameof(pricePaid));

        var item = new ShoppingTripItem();
        item.Create(Id, productId, quantity, pricePaid);
        return item;
    }
}