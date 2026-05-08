namespace ModaApp.Application.Features.UserRoles.Commands;

public record CreateUserRoleRequest : IRequest<OperationResult<CreateUserRoleResponse>>
{
    public int UserId { get; init; }
    public int RoleId { get; init; }
}
