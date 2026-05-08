namespace ModaApp.Application.Features.UserAddresses.Commands;

public record DeleteUserAddressRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
