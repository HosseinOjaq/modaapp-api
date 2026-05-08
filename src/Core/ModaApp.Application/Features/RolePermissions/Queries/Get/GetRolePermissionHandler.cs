using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.RolePermissions.Queries;

public sealed class GetRolePermissionHandler(IRolePermissionRepository repository)
    : IRequestHandler<GetRolePermissionRequest, OperationResult<GetRolePermissionResponse?>>
{
    public async Task<OperationResult<GetRolePermissionResponse?>> Handle(GetRolePermissionRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetRolePermissionResponse
        {
            Id = entity.Id,
            RoleId = entity.RoleId,
            PermissionId = entity.PermissionId
        };
    }
}
