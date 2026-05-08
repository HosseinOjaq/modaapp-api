namespace ModaApp.Domain.Entities;

public class ProductRating
{
    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public int UserId { get; private set; }
    public int Rating { get; private set; }

    public User User { get; private set; } = default!;
    public Product Product { get; private set; } = default!;

    public static ProductRating Create(int productId, int userId, int rating)
        => new()
        {
            ProductId = productId,
            UserId = userId,
            Rating = rating
        };

    public void Update(int rating)
        => Rating = rating;
}
