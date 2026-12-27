namespace GastroHomeCA.Application.Common.Interfaces;

using GastroHomeCA.Domain.Entities;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }

    DbSet<Category> Categories { get; }

    DbSet<Store> Stores { get; }

    DbSet<PriceHistory> PriceHistories { get; }

    DbSet<ShoppingTrip> ShoppingTrips { get; }

    DbSet<ShoppingTripItem> ShoppingTripItems { get; }

    DbSet<ShoppingList> ShoppingLists { get; }

    DbSet<ShoppingListItem> ShoppingListItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
