using ModaApp.Application.Models.Dtos;
using ModaApp.Common.Models;
using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record RegisterRequest : IRequest<OperationResult<AuthenticationResponse>>
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public GenderType Gender { get; init; } = GenderType.Male;
}
