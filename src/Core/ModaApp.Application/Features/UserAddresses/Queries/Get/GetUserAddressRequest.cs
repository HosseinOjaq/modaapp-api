namespace ModaApp.Application.Features.UserAddresses.Queries;

public record GetUserAddressRequest : IRequest<OperationResult<GetUserAddressResponse?>>
{
    public int Id { get; init; }
}
