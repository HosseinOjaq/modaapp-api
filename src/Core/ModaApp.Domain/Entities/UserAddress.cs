namespace ModaApp.Domain.Entities;

public class UserAddress
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string Postalcode { get; private set; } = default!;
    public bool IsDefault { get; private set; }

    public User User { get; private set; } = default!;

    public static UserAddress Create(int userId, string title, string address, string postalcode, bool isDefault)
        => new()
        {
            UserId = userId,
            Title = title,
            Address = address,
            Postalcode = postalcode,
            IsDefault = isDefault
        };

    public void Update(string title, string address, string postalcode, bool isDefault)
    {
        Title = title;
        Address = address;
        Postalcode = postalcode;
        IsDefault = isDefault;
    }
}
