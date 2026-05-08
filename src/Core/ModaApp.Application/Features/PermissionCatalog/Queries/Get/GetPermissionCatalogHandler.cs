using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.PermissionCatalog.Queries;

public sealed class GetPermissionCatalogHandler(IPermissionCatalogRepository repository)
    : IRequestHandler<GetPermissionCatalogRequest, OperationResult<GetPermissionCatalogResponse?>>
{
    public async Task<OperationResult<GetPermissionCatalogResponse?>> Handle(GetPermissionCatalogRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetPermissionCatalogResponse
        {
            Id = entity.Id,
            Title = entity.Title,
            Url = entity.Url,
            NameSpace = entity.NameSpace,
            ParentId = entity.ParentId,
            LevelTypeId = entity.LevelTypeId,
            Priority = entity.Priority,
            IsActive = entity.IsActive
        };
    }
}
