namespace ModaApp.Application.Features.RolePermissions.Queries;

public record GetRolePermissionRequest : IRequest<OperationResult<GetRolePermissionResponse?>>
{
    public int Id { get; init; }
}
