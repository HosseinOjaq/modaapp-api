using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.RolePermissions.Commands;

public sealed class CreateRolePermissionHandler(IUnitOfWork uow, IRolePermissionRepository repository)
    : IRequestHandler<CreateRolePermissionRequest, OperationResult<CreateRolePermissionResponse>>
{
    public async Task<OperationResult<CreateRolePermissionResponse>> Handle(CreateRolePermissionRequest request, CancellationToken cancellationToken)
    {
        var entity = RolePermission.Create(request.RoleId, request.PermissionId);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateRolePermissionResponse>.Fail();

        return new CreateRolePermissionResponse { Id = entity.Id };
    }
}
