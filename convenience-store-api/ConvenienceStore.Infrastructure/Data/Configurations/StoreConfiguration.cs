using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("STORES");
        builder.HasKey(s => s.StoreId);
        builder.Property(s => s.StoreId).HasColumnName("STORE_ID")
            .ValueGeneratedNever();
        builder.Property(s => s.Name).HasColumnName("NAME").HasMaxLength(150);
        builder.Property(s => s.Address).HasColumnName("ADDRESS").HasMaxLength(300);
        builder.Property(s => s.Phone).HasColumnName("PHONE").HasMaxLength(15);
        builder.Property(s => s.Lat).HasColumnName("LAT").HasColumnType("NUMBER(10,6)");
        builder.Property(s => s.Lng).HasColumnName("LNG").HasColumnType("NUMBER(10,6)");
        builder.Property(s => s.OpenTime).HasColumnName("OPEN_TIME").HasMaxLength(10);
        builder.Property(s => s.CloseTime).HasColumnName("CLOSE_TIME").HasMaxLength(10);
        builder.Property(s => s.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1)
            .HasDefaultValue('Y');
    }
}
