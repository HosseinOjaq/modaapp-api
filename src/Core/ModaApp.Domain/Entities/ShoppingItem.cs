namespace ModaApp.Domain.Entities;

public class ShoppingItem
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public int ProductVariantId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime Created_At { get; private set; }

    public Product Product { get; private set; } = default!;
    public ProductVariant ProductVariant { get; private set; } = default!;
    public User User { get; private set; } = default!;

    public static ShoppingItem Create(int userId, int productId, int productVariantId, int quantity)
        => new()
        {
            UserId = userId,
            ProductId = productId,
            ProductVariantId = productVariantId,
            Quantity = quantity,
            Created_At = DateTime.UtcNow
        };

    public void SetQuantity(int quantity)
        => Quantity = quantity;
}
