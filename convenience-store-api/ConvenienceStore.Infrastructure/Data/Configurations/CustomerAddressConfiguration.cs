using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CUSTOMER_ADDRESSES");
        builder.HasKey(a => a.AddressId);
        builder.Property(a => a.AddressId).HasColumnName("ADDRESS_ID")
            .ValueGeneratedNever();
        builder.Property(a => a.CustomerId).HasColumnName("CUSTOMER_ID");
        builder.Property(a => a.Label).HasColumnName("LABEL").HasMaxLength(50);
        builder.Property(a => a.Street).HasColumnName("STREET").HasMaxLength(200);
        builder.Property(a => a.District).HasColumnName("DISTRICT").HasMaxLength(100);
        builder.Property(a => a.City).HasColumnName("CITY").HasMaxLength(100);
        builder.Property(a => a.Lat).HasColumnName("LAT").HasColumnType("NUMBER(10,6)");
        builder.Property(a => a.Lng).HasColumnName("LNG").HasColumnType("NUMBER(10,6)");
        builder.Property(a => a.IsDefault).HasColumnName("IS_DEFAULT").HasMaxLength(1)
            .HasDefaultValue('N');

        builder.HasOne(a => a.Customer)
            .WithMany(c => c.Addresses)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.CustomerId);
    }
}
