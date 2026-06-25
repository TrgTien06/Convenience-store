using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("CUSTOMERS");
        builder.HasKey(c => c.CustomerId);
        builder.Property(c => c.CustomerId).HasColumnName("CUSTOMER_ID")
            .ValueGeneratedNever();
        builder.Property(c => c.FullName).HasColumnName("FULL_NAME").HasMaxLength(100);
        builder.Property(c => c.Phone).HasColumnName("PHONE").HasMaxLength(15);
        builder.Property(c => c.Email).HasColumnName("EMAIL").HasMaxLength(100);
        builder.Property(c => c.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(256);
        builder.Property(c => c.LoyaltyPoints).HasColumnName("LOYALTY_POINTS")
            .HasColumnType("NUMBER(10,2)");
        builder.Property(c => c.CreatedAt).HasColumnName("CREATED_AT");
        builder.Property(c => c.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1)
            .HasDefaultValue('Y');

        builder.HasIndex(c => c.Phone).IsUnique();
        builder.HasIndex(c => c.Email).IsUnique();
    }
}
