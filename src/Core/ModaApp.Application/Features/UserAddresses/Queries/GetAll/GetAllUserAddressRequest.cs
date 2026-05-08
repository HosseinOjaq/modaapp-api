namespace ModaApp.Application.Features.UserAddresses.Queries;

public record GetAllUserAddressRequest : IRequest<OperationResult<PagedResult<GetAllUserAddressResponse>>>
{
    public int? UserId { get; init; }
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
