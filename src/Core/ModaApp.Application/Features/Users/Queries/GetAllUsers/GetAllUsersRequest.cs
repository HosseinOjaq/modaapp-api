using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.Users.Queries;

public sealed record GetAllUsersRequest : IRequest<OperationResult<PagedResult<AdminUserListItemResponse>>>
{
    public string? UserName { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}

public sealed record AdminUserListItemResponse(
    int Id,
    string UserName,
    string? Email,
    string? PhoneNumber,
    string? FirstName,
    string? LastName,
    bool IsActive,
    bool LoginPermission,
    bool EmailConfirmed,
    bool PhoneNumberConfirmed);
