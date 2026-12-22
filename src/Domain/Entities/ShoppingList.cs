namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a persistent shopping list with its items.
/// </summary>
public class ShoppingList : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public DateTime CreatedDate { get; private set; }

    /// <summary>
    /// Creates a new shopping list.
    /// </summary>
    public void Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Shopping list name is required.", nameof(name));

        Name = name.Trim();
        CreatedDate = DateTime.UtcNow.Date;
    }

    /// <summary>
    /// Creates a new item for this list.
    /// </summary>
    public ShoppingListItem AddItem(int productId, int quantity, string? note = null)
    {
        if (productId <= 0) throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        var item = new ShoppingListItem();
        item.Create(Id, productId, quantity, note);
        return item;
    }
}