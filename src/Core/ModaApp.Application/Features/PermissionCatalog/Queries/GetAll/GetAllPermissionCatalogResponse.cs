using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.PermissionCatalog.Queries;

public sealed class GetAllPermissionCatalogResponse
{
    public PermissionType Id { get; init; }
    public string Title { get; init; } = default!;
    public string Url { get; init; } = default!;
    public string? NameSpace { get; init; }
    public PermissionType? ParentId { get; init; }
    public PermissionLevelType LevelTypeId { get; init; }
    public int Priority { get; init; }
    public bool IsActive { get; init; }
}
