using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("INVENTORY");
        builder.HasKey(i => i.InventoryId);
        builder.Property(i => i.InventoryId).HasColumnName("INVENTORY_ID")
            .ValueGeneratedNever();
        builder.Property(i => i.ProductId).HasColumnName("PRODUCT_ID");
        builder.Property(i => i.StoreId).HasColumnName("STORE_ID");
        builder.Property(i => i.Quantity).HasColumnName("QUANTITY")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(i => i.LowStockThreshold).HasColumnName("LOW_STOCK_THRESHOLD")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(i => i.LastUpdated).HasColumnName("LAST_UPDATED");

        builder.HasOne(i => i.Product)
            .WithMany(p => p.Inventories)
            .HasForeignKey(i => i.ProductId);

        builder.HasOne(i => i.Store)
            .WithMany(s => s.Inventories)
            .HasForeignKey(i => i.StoreId);

        builder.HasIndex(i => new { i.ProductId, i.StoreId }).IsUnique();
    }
}
