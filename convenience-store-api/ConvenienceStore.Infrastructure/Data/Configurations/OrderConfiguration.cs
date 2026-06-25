using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("ORDERS");
        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.OrderId).HasColumnName("ORDER_ID")
            .ValueGeneratedNever();
        builder.Property(o => o.CustomerId).HasColumnName("CUSTOMER_ID");
        builder.Property(o => o.StoreId).HasColumnName("STORE_ID");
        builder.Property(o => o.OrderType).HasColumnName("ORDER_TYPE").HasMaxLength(20);
        builder.Property(o => o.Status).HasColumnName("STATUS").HasMaxLength(30)
            .HasDefaultValue("PENDING");
        builder.Property(o => o.Subtotal).HasColumnName("SUBTOTAL")
            .HasColumnType("NUMBER(14,2)");
        builder.Property(o => o.ShippingFee).HasColumnName("SHIPPING_FEE")
            .HasColumnType("NUMBER(10,2)");
        builder.Property(o => o.DiscountAmount).HasColumnName("DISCOUNT_AMOUNT")
            .HasColumnType("NUMBER(10,2)");
        builder.Property(o => o.TotalAmount).HasColumnName("TOTAL_AMOUNT")
            .HasColumnType("NUMBER(14,2)");
        builder.Property(o => o.PaymentMethod).HasColumnName("PAYMENT_METHOD").HasMaxLength(30);
        builder.Property(o => o.PaymentStatus).HasColumnName("PAYMENT_STATUS").HasMaxLength(20)
            .HasDefaultValue("UNPAID");
        builder.Property(o => o.DeliveryAddressId).HasColumnName("DELIVERY_ADDRESS_ID");
        builder.Property(o => o.QrCode).HasColumnName("QR_CODE").HasMaxLength(200);
        builder.Property(o => o.Notes).HasColumnName("NOTES").HasMaxLength(500);
        builder.Property(o => o.CreatedAt).HasColumnName("CREATED_AT");
        builder.Property(o => o.CompletedAt).HasColumnName("COMPLETED_AT");

        builder.HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        builder.HasOne(o => o.Store)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.StoreId);

        builder.HasOne(o => o.DeliveryAddress)
            .WithMany()
            .HasForeignKey(o => o.DeliveryAddressId);

        builder.HasIndex(o => o.CustomerId);
        builder.HasIndex(o => new { o.StoreId, o.Status });
        builder.HasIndex(o => o.CreatedAt).IsDescending();
    }
}
