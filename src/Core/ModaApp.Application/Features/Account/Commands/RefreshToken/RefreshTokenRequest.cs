using ModaApp.Application.Models.Dtos;
using ModaApp.Common.Models;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record RefreshTokenRequest : IRequest<OperationResult<AuthenticationResponse>>
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
}
