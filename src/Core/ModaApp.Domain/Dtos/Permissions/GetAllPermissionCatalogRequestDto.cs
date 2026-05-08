using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Permissions;

public record GetAllPermissionCatalogRequestDto
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
