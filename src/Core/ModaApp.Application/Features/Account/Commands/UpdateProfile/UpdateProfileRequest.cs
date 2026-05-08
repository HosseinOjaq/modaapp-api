using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record UpdateProfileRequest : IRequest<OperationResult>
{
    public int UserId { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public GenderType? Gender { get; init; }
}
