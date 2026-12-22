namespace GastroHomeCA.Infrastructure.Data.Configurations;

using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core configuration for ShoppingListItem entity.
/// </summary>
public class ShoppingListItemConfiguration : IEntityTypeConfiguration<ShoppingListItem>
{
    public void Configure(EntityTypeBuilder<ShoppingListItem> builder)
    {
        // Define table name
        builder.ToTable("shopping_list_items");

        // Map properties
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.ShoppingListId)
            .HasColumnName("shopping_list_id")
            .IsRequired();

        builder.Property(e => e.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(e => e.Quantity)
            .IsRequired();

        builder.Property(e => e.Note)
            .HasMaxLength(500);

        builder.Property(e => e.IsPurchased)
            .HasColumnName("is_purchased")
            .IsRequired();

        builder.HasIndex(e => e.ShoppingListId);
    }
}