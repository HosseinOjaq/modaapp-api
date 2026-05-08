namespace ModaApp.Application.Features.UserRoles.Queries;

public record GetUserRoleRequest : IRequest<OperationResult<GetUserRoleResponse?>>
{
    public int Id { get; init; }
}
