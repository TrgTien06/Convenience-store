using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class StaffConfiguration : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable("STAFF");
        builder.HasKey(s => s.StaffId);
        builder.Property(s => s.StaffId).HasColumnName("STAFF_ID")
            .ValueGeneratedNever();
        builder.Property(s => s.FullName).HasColumnName("FULL_NAME").HasMaxLength(100);
        builder.Property(s => s.Phone).HasColumnName("PHONE").HasMaxLength(15);
        builder.Property(s => s.Email).HasColumnName("EMAIL").HasMaxLength(100);
        builder.Property(s => s.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(256);
        builder.Property(s => s.Role).HasColumnName("ROLE").HasMaxLength(30);
        builder.Property(s => s.StoreId).HasColumnName("STORE_ID");
        builder.Property(s => s.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1)
            .HasDefaultValue('Y');

        builder.HasOne(s => s.Store)
            .WithMany(st => st.StaffMembers)
            .HasForeignKey(s => s.StoreId);

        builder.HasIndex(s => s.Phone).IsUnique();
        builder.HasIndex(s => s.Email).IsUnique();
        builder.HasIndex(s => new { s.StoreId, s.Role });
    }
}
