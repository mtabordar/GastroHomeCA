namespace GastroHomeCA.Domain.Entities;

using GastroHomeCA.Domain.Common;

/// <summary>
/// Represents a store where shopping trips take place.
/// </summary>
public class Store : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public DateTime CreatedDate { get; private set; }

    public DateTime LastUpdatedDate { get; private set; }

    /// <summary>
    /// Creates a new store.
    /// </summary>
    public void Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Store name cannot be empty.", nameof(name));
        if (name.Length > 100) throw new ArgumentException("Store name cannot exceed 100 characters.", nameof(name));

        Name = name.Trim();
        CreatedDate = DateTime.UtcNow.Date;
        LastUpdatedDate = DateTime.UtcNow.Date;
    }

    /// <summary>
    /// Updates the store name.
    /// </summary>
    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Store name cannot be empty.", nameof(name));
        if (name.Length > 100) throw new ArgumentException("Store name cannot exceed 100 characters.", nameof(name));

        Name = name.Trim();
        LastUpdatedDate = DateTime.UtcNow.Date;
    }
}