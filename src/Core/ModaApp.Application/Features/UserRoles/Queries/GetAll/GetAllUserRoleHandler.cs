using ModaApp.Domain.Dtos.UserRoles;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserRoles.Queries;

public sealed class GetAllUserRoleHandler(IUserRoleRepository repository)
    : IRequestHandler<GetAllUserRoleRequest, OperationResult<PagedResult<GetAllUserRoleResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllUserRoleResponse>>> Handle(GetAllUserRoleRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllUserRoleRequestDto
        {
            UserId = request.UserId,
            RoleId = request.RoleId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllUserRoleResponse
        {
            Id = x.Id,
            UserId = x.UserId,
            RoleId = x.RoleId
        }).ToList();

        return PagedResult<GetAllUserRoleResponse>.Create(items, page);
    }
}
