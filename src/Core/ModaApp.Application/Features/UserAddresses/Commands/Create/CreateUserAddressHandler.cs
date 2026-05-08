using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.UserAddresses.Commands;

public sealed class CreateUserAddressHandler(IUnitOfWork uow, IUserAddressRepository repository)
    : IRequestHandler<CreateUserAddressRequest, OperationResult<CreateUserAddressResponse>>
{
    public async Task<OperationResult<CreateUserAddressResponse>> Handle(CreateUserAddressRequest request, CancellationToken cancellationToken)
    {
        var entity = UserAddress.Create(
            request.UserId,
            request.Title.Trim(),
            request.Address.Trim(),
            request.Postalcode.Trim(),
            request.IsDefault);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateUserAddressResponse>.Fail();

        return new CreateUserAddressResponse { Id = entity.Id };
    }
}
