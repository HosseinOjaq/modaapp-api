namespace ModaApp.Domain.Entities;

public class Brand
{
    public int Id { get; private set; }
    public string Title { get; private set; } = default!;
    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = default!;
    public ICollection<Product> Products { get; private set; } = default!;

    public static Brand Create(string title, int categoryId)
        => new()
        {
            Title = title,
            CategoryId = categoryId
        };

    public void Update(string title, int categoryId)
    {
        Title = title;
        CategoryId = categoryId;
    }
}
