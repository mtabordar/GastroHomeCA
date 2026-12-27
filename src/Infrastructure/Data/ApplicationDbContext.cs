namespace GastroHomeCA.Infrastructure.Data;

using System.Reflection;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<PriceHistory> PriceHistories => Set<PriceHistory>();

    public DbSet<ShoppingTrip> ShoppingTrips => Set<ShoppingTrip>();

    public DbSet<ShoppingTripItem> ShoppingTripItems => Set<ShoppingTripItem>();

    public DbSet<ShoppingList> ShoppingLists => Set<ShoppingList>();

    public DbSet<ShoppingListItem> ShoppingListItems => Set<ShoppingListItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}