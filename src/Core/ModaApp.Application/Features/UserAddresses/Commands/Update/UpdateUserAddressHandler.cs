using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.UserAddresses.Commands;

public sealed class UpdateUserAddressHandler(IUnitOfWork uow, IUserAddressRepository repository)
    : IRequestHandler<UpdateUserAddressRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateUserAddressRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(
            request.Title.Trim(),
            request.Address.Trim(),
            request.Postalcode.Trim(),
            request.IsDefault);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
