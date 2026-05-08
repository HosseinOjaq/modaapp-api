using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Roles.Commands;

public sealed class DeleteRoleHandler(IUnitOfWork uow, IRoleRepository repository)
    : IRequestHandler<DeleteRoleRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.RoleNotFound);

        if (await repository.HasAssignmentsAsync(request.Id, cancellationToken))
            return ErrorModel.Create("RoleInUse", ValidationMessages.RoleInUse);

        repository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
