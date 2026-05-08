using ModaApp.Application.Models.Services;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record LogoutRequest : IRequest<OperationResult>
{
    public string AccessToken { get; init; } = string.Empty;
}
