namespace ModaApp.Application.Features.UserRoles.Queries;

public record GetAllUserRoleRequest : IRequest<OperationResult<PagedResult<GetAllUserRoleResponse>>>
{
    public int? UserId { get; init; }
    public int? RoleId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
