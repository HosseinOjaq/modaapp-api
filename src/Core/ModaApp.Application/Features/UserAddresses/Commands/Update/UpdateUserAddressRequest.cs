namespace ModaApp.Application.Features.UserAddresses.Commands;

public record UpdateUserAddressRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public string Address { get; init; } = default!;
    public string Postalcode { get; init; } = default!;
    public bool IsDefault { get; init; }
}
