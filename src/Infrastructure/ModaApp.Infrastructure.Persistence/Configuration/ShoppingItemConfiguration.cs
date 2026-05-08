using ModaApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ModaApp.Infrastructure.Persistence.Configuration;

internal class ShoppingItemConfiguration : IEntityTypeConfiguration<ShoppingItem>
{
    public void Configure(EntityTypeBuilder<ShoppingItem> builder)
    {
        builder.HasIndex(x => new { x.UserId, x.ProductVariantId }).IsUnique();

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.HasOne(p => p.User)
            .WithMany(c => c.ShippingItems)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Product)
            .WithMany(c => c.ShoppingItems)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ProductVariant)
            .WithMany()
            .HasForeignKey(p => p.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
