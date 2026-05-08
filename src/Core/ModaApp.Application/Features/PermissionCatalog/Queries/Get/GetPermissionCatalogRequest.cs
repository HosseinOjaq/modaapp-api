using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.PermissionCatalog.Queries;

public record GetPermissionCatalogRequest : IRequest<OperationResult<GetPermissionCatalogResponse?>>
{
    public PermissionType Id { get; init; }
}
