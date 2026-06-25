using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class FlashSaleConfiguration : IEntityTypeConfiguration<FlashSale>
{
    public void Configure(EntityTypeBuilder<FlashSale> builder)
    {
        builder.ToTable("FLASH_SALES");
        builder.HasKey(fs => fs.FlashSaleId);
        builder.Property(fs => fs.FlashSaleId).HasColumnName("FLASH_SALE_ID")
            .ValueGeneratedNever();
        builder.Property(fs => fs.ProductId).HasColumnName("PRODUCT_ID");
        builder.Property(fs => fs.StoreId).HasColumnName("STORE_ID");
        builder.Property(fs => fs.DiscountPct).HasColumnName("DISCOUNT_PCT")
            .HasColumnType("NUMBER(5,2)");
        builder.Property(fs => fs.StartTime).HasColumnName("START_TIME");
        builder.Property(fs => fs.EndTime).HasColumnName("END_TIME");
        builder.Property(fs => fs.TriggeredBy).HasColumnName("TRIGGERED_BY").HasMaxLength(20)
            .HasDefaultValue("MANUAL");
        builder.Property(fs => fs.LotId).HasColumnName("LOT_ID");
        builder.Property(fs => fs.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1)
            .HasDefaultValue('Y');

        builder.HasOne(fs => fs.Product)
            .WithMany(p => p.FlashSales)
            .HasForeignKey(fs => fs.ProductId);

        builder.HasOne(fs => fs.Store)
            .WithMany()
            .HasForeignKey(fs => fs.StoreId);

        builder.HasOne(fs => fs.Lot)
            .WithMany()
            .HasForeignKey(fs => fs.LotId);

        builder.HasIndex(fs => new { fs.IsActive, fs.StartTime, fs.EndTime });
        builder.HasIndex(fs => new { fs.ProductId, fs.StoreId });
    }
}
