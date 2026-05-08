namespace ModaApp.Domain.Entities;

public class ProductLike
{
    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public int UserId { get; private set; }

    public User User { get; private set; } = default!;
    public Product Product { get; private set; } = default!;

    public static ProductLike Create(int productId, int userId)
        => new()
        {
            ProductId = productId,
            UserId = userId
        };
}
