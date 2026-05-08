using ModaApp.Domain.Dtos.RolePermissions;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.RolePermissions.Queries;

public sealed class GetAllRolePermissionHandler(IRolePermissionRepository repository)
    : IRequestHandler<GetAllRolePermissionRequest, OperationResult<PagedResult<GetAllRolePermissionResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllRolePermissionResponse>>> Handle(GetAllRolePermissionRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllRolePermissionRequestDto
        {
            RoleId = request.RoleId,
            PermissionId = request.PermissionId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllRolePermissionResponse
        {
            Id = x.Id,
            RoleId = x.RoleId,
            PermissionId = x.PermissionId
        }).ToList();

        return PagedResult<GetAllRolePermissionResponse>.Create(items, page);
    }
}
