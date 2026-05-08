namespace ModaApp.Application.Features.UserRoles.Queries;

public sealed class GetAllUserRoleResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public int RoleId { get; init; }
}
