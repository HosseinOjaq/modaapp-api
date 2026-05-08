using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Account.Queries;

public sealed record GetProfileRequest(int UserId) : IRequest<OperationResult<ProfileResponse>>;

public sealed record ProfileResponse
{
    public int Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public bool EmailConfirmed { get; init; }
    public string? PhoneNumber { get; init; }
    public bool PhoneNumberConfirmed { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public GenderType? Gender { get; init; }
}
