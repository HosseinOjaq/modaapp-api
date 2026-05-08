using ModaApp.Application.Models.Dtos;
using ModaApp.Common.Models;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record SignInRequest : IRequest<OperationResult<AuthenticationResponse>>
{
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
