namespace ModaApp.Application.Features.UserAddresses.Queries;

public sealed class GetAllUserAddressResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public string Title { get; init; } = default!;
    public string Address { get; init; } = default!;
    public string Postalcode { get; init; } = default!;
    public bool IsDefault { get; init; }
}
