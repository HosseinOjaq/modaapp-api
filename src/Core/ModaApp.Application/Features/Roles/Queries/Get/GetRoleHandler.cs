using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Roles.Queries;

public sealed class GetRoleHandler(IRoleRepository repository)
    : IRequestHandler<GetRoleRequest, OperationResult<GetRoleResponse?>>
{
    public async Task<OperationResult<GetRoleResponse?>> Handle(GetRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.RoleNotFound);

        return new GetRoleResponse
        {
            Id = entity.Id,
            Title = entity.Title,
            IsActive = entity.IsActive
        };
    }
}
