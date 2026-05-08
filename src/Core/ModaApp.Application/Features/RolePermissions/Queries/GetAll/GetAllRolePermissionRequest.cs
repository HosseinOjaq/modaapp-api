using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.RolePermissions.Queries;

public record GetAllRolePermissionRequest : IRequest<OperationResult<PagedResult<GetAllRolePermissionResponse>>>
{
    public int? RoleId { get; init; }
    public PermissionType? PermissionId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
