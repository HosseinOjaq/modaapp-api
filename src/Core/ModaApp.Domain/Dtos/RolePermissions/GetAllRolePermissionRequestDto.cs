using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Dtos.RolePermissions;

public record GetAllRolePermissionRequestDto
{
    public int? RoleId { get; init; }
    public PermissionType? PermissionId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
