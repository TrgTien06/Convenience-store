using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("CATEGORIES");
        builder.HasKey(c => c.CategoryId);
        builder.Property(c => c.CategoryId).HasColumnName("CATEGORY_ID")
            .ValueGeneratedNever();
        builder.Property(c => c.Name).HasColumnName("NAME").HasMaxLength(100);
        builder.Property(c => c.ParentId).HasColumnName("PARENT_ID");
        builder.Property(c => c.IsPerishable).HasColumnName("IS_PERISHABLE").HasMaxLength(1)
            .HasDefaultValue('N');
        builder.Property(c => c.AllowReturn).HasColumnName("ALLOW_RETURN").HasMaxLength(1)
            .HasDefaultValue('Y');

        builder.HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
