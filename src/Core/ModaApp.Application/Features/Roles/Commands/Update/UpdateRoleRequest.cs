namespace ModaApp.Application.Features.Roles.Commands;

public record UpdateRoleRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public bool IsActive { get; init; }
}
