namespace ModaApp.Application.Features.PermissionCatalog.Queries;

public record GetAllPermissionCatalogRequest : IRequest<OperationResult<PagedResult<GetAllPermissionCatalogResponse>>>
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
