namespace ModaApp.Application.Features.Roles.Queries;

public record GetRoleRequest : IRequest<OperationResult<GetRoleResponse?>>
{
    public int Id { get; init; }
}
