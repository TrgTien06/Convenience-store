using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("PRODUCTS");
        builder.HasKey(p => p.ProductId);
        builder.Property(p => p.ProductId).HasColumnName("PRODUCT_ID")
            .ValueGeneratedNever();
        builder.Property(p => p.Sku).HasColumnName("SKU").HasMaxLength(50).IsRequired();
        builder.Property(p => p.Name).HasColumnName("NAME").HasMaxLength(200).IsRequired();
        builder.Property(p => p.CategoryId).HasColumnName("CATEGORY_ID");
        builder.Property(p => p.UnitPrice).HasColumnName("UNIT_PRICE")
            .HasColumnType("NUMBER(12,2)");
        builder.Property(p => p.CostPrice).HasColumnName("COST_PRICE")
            .HasColumnType("NUMBER(12,2)");
        builder.Property(p => p.Unit).HasColumnName("UNIT").HasMaxLength(30);
        builder.Property(p => p.Description).HasColumnName("DESCRIPTION");
        builder.Property(p => p.ImageUrl).HasColumnName("IMAGE_URL").HasMaxLength(500);
        builder.Property(p => p.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1)
            .HasDefaultValue('Y');

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        builder.HasIndex(p => p.Sku).IsUnique();
        builder.HasIndex(p => p.CategoryId);
    }
}
