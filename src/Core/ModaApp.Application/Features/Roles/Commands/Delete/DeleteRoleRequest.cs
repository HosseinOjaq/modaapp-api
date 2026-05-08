namespace ModaApp.Application.Features.Roles.Commands;

public record DeleteRoleRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
