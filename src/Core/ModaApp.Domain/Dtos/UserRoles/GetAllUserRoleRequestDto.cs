using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.UserRoles;

public record GetAllUserRoleRequestDto
{
    public int? UserId { get; init; }
    public int? RoleId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
