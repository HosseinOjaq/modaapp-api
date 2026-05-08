namespace ModaApp.Application.Features.Roles.Commands;

public record CreateRoleRequest : IRequest<OperationResult<CreateRoleResponse>>
{
    public string Title { get; init; } = default!;
}
