using ModaApp.Domain.Dtos.Roles;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Roles.Queries;

public sealed class GetAllRoleHandler(IRoleRepository repository)
    : IRequestHandler<GetAllRoleRequest, OperationResult<PagedResult<GetAllRoleResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllRoleResponse>>> Handle(GetAllRoleRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllRoleRequestDto
        {
            Title = request.Title,
            IsActive = request.IsActive,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllRoleResponse
        {
            Id = x.Id,
            Title = x.Title,
            IsActive = x.IsActive
        }).ToList();

        return PagedResult<GetAllRoleResponse>.Create(items, page);
    }
}
