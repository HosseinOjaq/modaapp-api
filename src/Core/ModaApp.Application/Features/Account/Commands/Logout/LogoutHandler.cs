using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Models.Services;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class LogoutHandler(IAccountingService accountingService)
    : IRequestHandler<LogoutRequest, OperationResult>
{
    public async Task<OperationResult> Handle(LogoutRequest request, CancellationToken cancellationToken)
    {
        var result = await accountingService.BlockTokenAsync(new CheckTokenRequestDto(request.AccessToken));
        if (!result.IsSuccess)
            return new OperationResult(false, result.Status, result.Messages);
        return OperationResult.Success();
    }
}
