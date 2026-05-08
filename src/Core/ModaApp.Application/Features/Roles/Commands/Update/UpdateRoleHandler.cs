using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Roles.Commands;

public sealed class UpdateRoleHandler(IUnitOfWork uow, IRoleRepository repository)
    : IRequestHandler<UpdateRoleRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.RoleNotFound);

        entity.Update(request.Title.Trim(), request.IsActive);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
