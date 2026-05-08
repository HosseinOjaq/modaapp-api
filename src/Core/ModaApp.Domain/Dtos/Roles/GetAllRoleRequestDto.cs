using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Roles;

public record GetAllRoleRequestDto
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
