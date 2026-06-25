using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class ProductLotConfiguration : IEntityTypeConfiguration<ProductLot>
{
    public void Configure(EntityTypeBuilder<ProductLot> builder)
    {
        builder.ToTable("PRODUCT_LOTS");
        builder.HasKey(pl => pl.LotId);
        builder.Property(pl => pl.LotId).HasColumnName("LOT_ID")
            .ValueGeneratedNever();
        builder.Property(pl => pl.ProductId).HasColumnName("PRODUCT_ID");
        builder.Property(pl => pl.StoreId).HasColumnName("STORE_ID");
        builder.Property(pl => pl.LotNumber).HasColumnName("LOT_NUMBER").HasMaxLength(50);
        builder.Property(pl => pl.MfgDate).HasColumnName("MFG_DATE");
        builder.Property(pl => pl.ExpDate).HasColumnName("EXP_DATE");
        builder.Property(pl => pl.Quantity).HasColumnName("QUANTITY")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(pl => pl.RemainingQty).HasColumnName("REMAINING_QTY")
            .HasColumnType("NUMBER(10,3)");
        builder.Property(pl => pl.ImportDate).HasColumnName("IMPORT_DATE");

        builder.HasOne(pl => pl.Product)
            .WithMany(p => p.ProductLots)
            .HasForeignKey(pl => pl.ProductId);

        builder.HasOne(pl => pl.Store)
            .WithMany()
            .HasForeignKey(pl => pl.StoreId);

        builder.HasIndex(pl => new { pl.ExpDate, pl.StoreId, pl.RemainingQty });
    }
}
