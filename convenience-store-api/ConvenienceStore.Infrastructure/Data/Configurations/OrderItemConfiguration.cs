using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("ORDER_ITEMS");
        builder.HasKey(oi => oi.OrderItemId);
        builder.Property(oi => oi.OrderItemId).HasColumnName("ORDER_ITEM_ID")
            .ValueGeneratedNever();
        builder.Property(oi => oi.OrderId).HasColumnName("ORDER_ID");
        builder.Property(oi => oi.ProductId).HasColumnName("PRODUCT_ID");
        builder.Property(oi => oi.LotId).HasColumnName("LOT_ID");
        builder.Property(oi => oi.Quantity).HasColumnName("QUANTITY")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(oi => oi.UnitPrice).HasColumnName("UNIT_PRICE")
            .HasColumnType("NUMBER(12,2)");
        builder.Property(oi => oi.ItemDiscount).HasColumnName("ITEM_DISCOUNT")
            .HasColumnType("NUMBER(10,2)");
        builder.Property(oi => oi.LineTotal).HasColumnName("LINE_TOTAL")
            .HasColumnType("NUMBER(14,2)");

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);

        builder.HasOne(oi => oi.Lot)
            .WithMany()
            .HasForeignKey(oi => oi.LotId);

        builder.HasIndex(oi => oi.OrderId);
        builder.HasIndex(oi => oi.ProductId);
    }
}
