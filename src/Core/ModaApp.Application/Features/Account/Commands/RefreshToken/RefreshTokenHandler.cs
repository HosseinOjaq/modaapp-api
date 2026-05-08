using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Models.Dtos;
using ModaApp.Application.Models.Services;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class RefreshTokenHandler(IAccountingService accountingService)
    : IRequestHandler<RefreshTokenRequest, OperationResult<AuthenticationResponse>>
{
    public async Task<OperationResult<AuthenticationResponse>> Handle(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var session = await accountingService.RefreshTokenAsync(request.AccessToken, request.RefreshToken);
        if (!session.IsSuccess || session.Result is null)
            return session.Messages;

        var t = session.Result;
        return new AuthenticationResponse(t.AccessToken, t.RefreshToken, t.TokenType, t.ExpiresIn);
    }
}
