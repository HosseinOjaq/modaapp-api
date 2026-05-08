using ModaApp.Domain.Dtos.Permissions;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.PermissionCatalog.Queries;

public sealed class GetAllPermissionCatalogHandler(IPermissionCatalogRepository repository)
    : IRequestHandler<GetAllPermissionCatalogRequest, OperationResult<PagedResult<GetAllPermissionCatalogResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllPermissionCatalogResponse>>> Handle(GetAllPermissionCatalogRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllPermissionCatalogRequestDto
        {
            Title = request.Title,
            IsActive = request.IsActive,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllPermissionCatalogResponse
        {
            Id = x.Id,
            Title = x.Title,
            Url = x.Url,
            NameSpace = x.NameSpace,
            ParentId = x.ParentId,
            LevelTypeId = x.LevelTypeId,
            Priority = x.Priority,
            IsActive = x.IsActive
        }).ToList();

        return PagedResult<GetAllPermissionCatalogResponse>.Create(items, page);
    }
}
