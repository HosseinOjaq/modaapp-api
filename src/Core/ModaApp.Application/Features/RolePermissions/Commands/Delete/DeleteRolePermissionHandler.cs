using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.RolePermissions.Commands;

public sealed class DeleteRolePermissionHandler(IUnitOfWork uow, IRolePermissionRepository repository)
    : IRequestHandler<DeleteRolePermissionRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteRolePermissionRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        repository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
