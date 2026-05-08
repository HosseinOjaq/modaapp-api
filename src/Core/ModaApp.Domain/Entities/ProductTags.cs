namespace ModaApp.Domain.Entities;

public class ProductTags
{
    public int Id { get; private set; }
    public int TagId { get; private set; }
    public int ProductId { get; private set; }

    public Tag Tags { get; private set; } = default!;
    public Product Product { get; private set; } = default!;

    public static ProductTags Create(int productId, int tagId)
        => new()
        {
            ProductId = productId,
            TagId = tagId
        };
}
