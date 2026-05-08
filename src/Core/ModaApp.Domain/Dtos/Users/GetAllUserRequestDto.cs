using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Users;

public record GetAllUserRequestDto
{
    public string? UserName { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
