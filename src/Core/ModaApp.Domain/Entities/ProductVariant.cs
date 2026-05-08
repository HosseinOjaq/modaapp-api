namespace ModaApp.Domain.Entities;

public class ProductVariant
{
    public int Id { get; private set; }
    public int ProductSizeId { get; private set; }
    public int ProductColorId { get; private set; }
    public decimal Price { get; private set; }
    public int ProductId { get; private set; }
    public int Count { get; private set; }

    public ProductSize ProductSize { get; private set; } = default!;
    public ProductColor ProductColor { get; private set; } = default!;
    public Product Product { get; private set; } = default!;

    public static ProductVariant Create(int productId, int productSizeId, int productColorId, decimal price, int count)
        => new()
        {
            ProductId = productId,
            ProductSizeId = productSizeId,
            ProductColorId = productColorId,
            Price = price,
            Count = count
        };

    public void Update(int productSizeId, int productColorId, decimal price, int count)
    {
        ProductSizeId = productSizeId;
        ProductColorId = productColorId;
        Price = price;
        Count = count;
    }

    /// <summary>کاهش موجودی هنگام ثبت سفارش؛ در صورت ناکافی بودن false.</summary>
    public bool TryDecreaseStock(int quantity)
    {
        if (quantity <= 0 || Count < quantity)
            return false;

        Count -= quantity;
        return true;
    }

    /// <summary>بازگرداندن موجودی پس از لغو سفارش.</summary>
    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            return;

        Count += quantity;
    }
}
