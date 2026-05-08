using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserAddresses.Queries;

public sealed class GetUserAddressHandler(IUserAddressRepository repository)
    : IRequestHandler<GetUserAddressRequest, OperationResult<GetUserAddressResponse?>>
{
    public async Task<OperationResult<GetUserAddressResponse?>> Handle(GetUserAddressRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetUserAddressResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Title = entity.Title,
            Address = entity.Address,
            Postalcode = entity.Postalcode,
            IsDefault = entity.IsDefault
        };
    }
}
