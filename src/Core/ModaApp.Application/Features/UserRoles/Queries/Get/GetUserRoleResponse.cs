namespace ModaApp.Application.Features.UserRoles.Queries;

public sealed class GetUserRoleResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public int RoleId { get; init; }
}
