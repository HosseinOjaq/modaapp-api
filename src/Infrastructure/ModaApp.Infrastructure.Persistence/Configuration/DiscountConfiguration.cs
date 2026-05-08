using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ModaApp.Infrastructure.Persistence.Configuration;

internal class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        builder.Property(x => x.TargetType)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(x => x.ValueType)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(x => x.Value)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.MinDiscountAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.MaxDiscountAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(d => d.Product)
            .WithMany(p => p.Discounts)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.User)
            .WithMany(u => u.Discounts)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Category)
            .WithMany(c => c.Discounts)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.ProductSize)
            .WithMany()
            .HasForeignKey(d => d.ProductSizeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.ProductColor)
            .WithMany()
            .HasForeignKey(d => d.ProductColorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TargetType, x.ProductId, x.ProductSizeId, x.ProductColorId, x.IsActive })
            .HasDatabaseName("IX_Discount_Target_Product_Size_Color_Active");

        builder.HasIndex(x => new { x.TargetType, x.UserId, x.IsActive })
            .HasDatabaseName("IX_Discount_Target_User_Active");

        builder.HasIndex(x => new { x.TargetType, x.CategoryId, x.IsActive })
            .HasDatabaseName("IX_Discount_Target_Category_Active");
    }
}
