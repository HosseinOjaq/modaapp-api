namespace ModaApp.Domain.Entities;

public class OrderDetail
{
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int ProductId { get; private set; }
    public int? ProductVariantId { get; private set; }
    public int Count { get; private set; }
    /// <summary>قیمت واحد نهایی پس از تخفیف سطح خط.</summary>
    public decimal Price { get; private set; }

    public Order Order { get; private set; } = default!;
    public Product Product { get; private set; } = default!;
    public ProductVariant? ProductVariant { get; private set; }

    public static OrderDetail Create(int orderId, int productId, int? productVariantId, int count, decimal unitPrice)
        => new()
        {
            OrderId = orderId,
            ProductId = productId,
            ProductVariantId = productVariantId,
            Count = count,
            Price = unitPrice
        };

    public void Update(int count, decimal unitPrice)
    {
        Count = count;
        Price = unitPrice;
    }
}
