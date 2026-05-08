using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.RolePermissions.Commands;

public record CreateRolePermissionRequest : IRequest<OperationResult<CreateRolePermissionResponse>>
{
    public int RoleId { get; init; }
    public PermissionType PermissionId { get; init; }
}
