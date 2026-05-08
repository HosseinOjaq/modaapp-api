using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserRoles.Queries;

public sealed class GetUserRoleHandler(IUserRoleRepository repository)
    : IRequestHandler<GetUserRoleRequest, OperationResult<GetUserRoleResponse?>>
{
    public async Task<OperationResult<GetUserRoleResponse?>> Handle(GetUserRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetUserRoleResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            RoleId = entity.RoleId
        };
    }
}
