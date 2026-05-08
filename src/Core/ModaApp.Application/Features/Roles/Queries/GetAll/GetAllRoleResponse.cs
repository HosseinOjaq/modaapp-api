namespace ModaApp.Application.Features.Roles.Queries;

public sealed class GetAllRoleResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public bool IsActive { get; init; }
}
