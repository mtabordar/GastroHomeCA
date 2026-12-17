namespace GastroHomeCA.Infrastructure.Data.Configurations;

using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core configuration for PriceHistory entity.
/// </summary>
public class PriceHistoryConfiguration : IEntityTypeConfiguration<PriceHistory>
{
    public void Configure(EntityTypeBuilder<PriceHistory> builder)
    {
        // Define table name
        builder.ToTable("price_history");

        // Map properties
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.ProductId)
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(e => e.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.RecordedDate)
            .HasColumnName("recorded_date");

        builder.HasIndex(e => e.ProductId);
    }
}