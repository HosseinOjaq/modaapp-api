using ModaApp.Domain.Dtos.UserAddresses;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserAddresses.Queries;

public sealed class GetAllUserAddressHandler(IUserAddressRepository repository)
    : IRequestHandler<GetAllUserAddressRequest, OperationResult<PagedResult<GetAllUserAddressResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllUserAddressResponse>>> Handle(GetAllUserAddressRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllUserAddressRequestDto
        {
            UserId = request.UserId,
            Title = request.Title,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllUserAddressResponse
        {
            Id = x.Id,
            UserId = x.UserId,
            Title = x.Title,
            Address = x.Address,
            Postalcode = x.Postalcode,
            IsDefault = x.IsDefault
        }).ToList();

        return PagedResult<GetAllUserAddressResponse>.Create(items, page);
    }
}
