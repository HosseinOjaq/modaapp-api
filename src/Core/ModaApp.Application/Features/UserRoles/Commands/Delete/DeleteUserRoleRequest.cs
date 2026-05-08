namespace ModaApp.Application.Features.UserRoles.Commands;

public record DeleteUserRoleRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
