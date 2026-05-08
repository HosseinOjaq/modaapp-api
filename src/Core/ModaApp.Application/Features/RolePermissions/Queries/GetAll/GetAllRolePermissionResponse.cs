using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.RolePermissions.Queries;

public sealed class GetAllRolePermissionResponse
{
    public int Id { get; init; }
    public int RoleId { get; init; }
    public PermissionType PermissionId { get; init; }
}
