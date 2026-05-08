namespace ModaApp.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string ShippingTime { get; private set; } = default!;
    public int CategoryId { get; private set; }
    public int BrandId { get; private set; }
    public bool Active { get; private set; }

    public Brand Brand { get; private set; } = default!;
    public Category Category { get; private set; } = default!;

    public ICollection<ShoppingItem> ShoppingItems { get; private set; } = default!;
    public ICollection<ProductFile> ProductFiles { get; private set; } = default!;
    public ICollection<OrderDetail> OrderDetails { get; private set; } = default!;
    public ICollection<ProductRating> ProductRatings { get; private set; } = default!;
    public ICollection<ProductTags> ProductTags { get; private set; } = default!;
    public ICollection<ProductVariant> ProductVariants { get; private set; } = default!;
    public ICollection<ProductLike> ProductLikes { get; private set; } = default!;
    public ICollection<Discount> Discounts { get; private set; } = default!;

    public static Product Create(
        string title,
        string description,
        string shippingTime,
        int categoryId,
        int brandId,
        bool active = true)
        => new()
        {
            Title = title,
            Description = description,
            ShippingTime = shippingTime,
            CategoryId = categoryId,
            BrandId = brandId,
            Active = active
        };

    public void Update(
        string title,
        string description,
        string shippingTime,
        int categoryId,
        int brandId,
        bool active)
    {
        Title = title;
        Description = description;
        ShippingTime = shippingTime;
        CategoryId = categoryId;
        BrandId = brandId;
        Active = active;
    }
}
