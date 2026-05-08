namespace ModaApp.Domain.Entities;

public class Tag
{
    public int Id { get; private set; }
    public string Title { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    public ICollection<ProductTags> ProductTags { get; private set; } = default!;

    public static Tag Create(string title)
        => new() { Title = title };

    public void Update(string title, bool isActive)
    {
        Title = title;
        IsActive = isActive;
    }
}
