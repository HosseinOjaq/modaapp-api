namespace ModaApp.Domain.Entities;

public class ProductSize
{
    public int Id { get; private set; }
    public string Title { get; private set; } = default!;

    public ICollection<ProductVariant> ProductVariants { get; private set; } = default!;

    public static ProductSize Create(string title)
        => new() { Title = title };

    public void Update(string title)
        => Title = title;
}
