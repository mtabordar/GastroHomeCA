namespace GastroHomeCA.Infrastructure.Data.Configurations;

using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core configuration for ShoppingTrip entity.
/// </summary>
public class ShoppingTripConfiguration : IEntityTypeConfiguration<ShoppingTrip>
{
    public void Configure(EntityTypeBuilder<ShoppingTrip> builder)
    {
        // Define table name
        builder.ToTable("shopping_trips");

        // Map properties
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.TripDate)
            .HasColumnName("trip_date")
            .IsRequired();

        builder.Property(e => e.Note)
            .HasMaxLength(500);

        builder.Property(e => e.StoreId)
            .HasColumnName("store_id");

        builder.HasOne<Store>()
            .WithMany()
            .HasForeignKey(e => e.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}