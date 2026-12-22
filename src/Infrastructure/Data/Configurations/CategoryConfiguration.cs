namespace GastroHomeCA.Infrastructure.Data.Configurations;

using GastroHomeCA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// EF Core configuration for Category entity.
/// </summary>
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Define table name
        builder.ToTable("categories");

        // Map properties
        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.CreatedDate)
            .HasColumnName("created_date")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.LastUpdatedDate)
            .HasColumnName("last_updated_date");

        // Enforce unique category names
        builder.HasIndex(e => e.Name)
            .IsUnique();
    }
}