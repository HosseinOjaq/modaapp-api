using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Users.Queries;

public sealed record GetUserForAdminRequest(int Id) : IRequest<OperationResult<AdminUserDetailsResponse>>;

public sealed record AdminUserDetailsResponse
{
    public int Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public bool EmailConfirmed { get; init; }
    public string? PhoneNumber { get; init; }
    public bool PhoneNumberConfirmed { get; init; }
    public bool LoginPermission { get; init; }
    public bool IsActive { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public GenderType? Gender { get; init; }
    public string? EconomicCode { get; init; }
    public DateTime? LastLoginDateOnUtc { get; init; }
}
