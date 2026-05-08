namespace ModaApp.Domain.Entities;

public class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;
    public int? ParentCategoryId { get; private set; }

    public Category? ParentCategory { get; private set; }
    public ICollection<Category> ChildCategories { get; private set; } = default!;
    public ICollection<Product> Products { get; private set; } = default!;
    public ICollection<Brand> Brands { get; private set; } = default!;
    public ICollection<Discount> Discounts { get; private set; } = default!;

    public static Category Create(string name, int? parentCategoryId)
        => new()
        {
            Name = name,
            ParentCategoryId = parentCategoryId
        };

    public void Update(string name, int? parentCategoryId)
    {
        Name = name;
        ParentCategoryId = parentCategoryId;
    }
}
