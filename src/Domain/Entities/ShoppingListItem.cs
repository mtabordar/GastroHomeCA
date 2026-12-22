namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a product on a shopping list, with optional purchase tracking.
/// </summary>
public class ShoppingListItem : BaseEntity
{
    public int ShoppingListId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public string? Note { get; private set; }

    public bool IsPurchased { get; private set; }

    /// <summary>
    /// Creates a new shopping list item.
    /// </summary>
    public void Create(int shoppingListId, int productId, int quantity, string? note = null)
    {
        if (shoppingListId <= 0) throw new ArgumentException("Shopping list ID must be greater than zero.", nameof(shoppingListId));
        if (productId <= 0) throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        ShoppingListId = shoppingListId;
        ProductId = productId;
        Quantity = quantity;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        IsPurchased = false;
    }

    /// <summary>
    /// Updates the item quantity.
    /// </summary>
    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        Quantity = quantity;
    }

    /// <summary>
    /// Updates the item note.
    /// </summary>
    public void UpdateNote(string? note)
    {
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    /// <summary>
    /// Marks the item as purchased or not purchased.
    /// </summary>
    public void SetPurchased(bool isPurchased)
    {
        IsPurchased = isPurchased;
    }
}