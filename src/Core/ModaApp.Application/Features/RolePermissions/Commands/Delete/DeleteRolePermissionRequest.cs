namespace ModaApp.Application.Features.RolePermissions.Commands;

public record DeleteRolePermissionRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
