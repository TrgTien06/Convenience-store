using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class ReturnConfiguration : IEntityTypeConfiguration<Return>
{
    public void Configure(EntityTypeBuilder<Return> builder)
    {
        builder.ToTable("RETURNS");
        builder.HasKey(r => r.ReturnId);
        builder.Property(r => r.ReturnId).HasColumnName("RETURN_ID")
            .ValueGeneratedNever();
        builder.Property(r => r.OrderId).HasColumnName("ORDER_ID");
        builder.Property(r => r.OrderItemId).HasColumnName("ORDER_ITEM_ID");
        builder.Property(r => r.CustomerId).HasColumnName("CUSTOMER_ID");
        builder.Property(r => r.Reason).HasColumnName("REASON").HasMaxLength(500);
        builder.Property(r => r.ImageUrls).HasColumnName("IMAGE_URLS");
        builder.Property(r => r.QuantityReturn).HasColumnName("QUANTITY_RETURN")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(r => r.Status).HasColumnName("STATUS").HasMaxLength(20)
            .HasDefaultValue("PENDING");
        builder.Property(r => r.Resolution).HasColumnName("RESOLUTION").HasMaxLength(20);
        builder.Property(r => r.RefundAmount).HasColumnName("REFUND_AMOUNT")
            .HasColumnType("NUMBER(12,2)");
        builder.Property(r => r.ApprovedBy).HasColumnName("APPROVED_BY");
        builder.Property(r => r.CreatedAt).HasColumnName("CREATED_AT");
        builder.Property(r => r.ResolvedAt).HasColumnName("RESOLVED_AT");

        builder.HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId);

        builder.HasOne(r => r.OrderItem)
            .WithMany()
            .HasForeignKey(r => r.OrderItemId);

        builder.HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId);

        builder.HasOne(r => r.ApprovedByStaff)
            .WithMany()
            .HasForeignKey(r => r.ApprovedBy);

        builder.HasIndex(r => r.OrderId);
        builder.HasIndex(r => new { r.CustomerId, r.Status });
    }
}
