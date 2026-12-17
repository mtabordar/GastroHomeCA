namespace GastroHomeCA.Infrastructure.Data.Configurations;

using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core configuration for ShoppingTripItem entity.
/// </summary>
public class ShoppingTripItemConfiguration : IEntityTypeConfiguration<ShoppingTripItem>
{
    public void Configure(EntityTypeBuilder<ShoppingTripItem> builder)
    {
        // Define table name
        builder.ToTable("shopping_trip_items");

        // Map properties
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.ShoppingTripId)
            .HasColumnName("shopping_trip_id")
            .IsRequired();

        builder.Property(e => e.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(e => e.Quantity)
            .IsRequired();

        builder.Property(e => e.PricePaid)
            .HasColumnName("price_paid")
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.HasIndex(e => e.ShoppingTripId);
    }
}