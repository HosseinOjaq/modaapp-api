using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Models.Dtos;
using ModaApp.Application.Models.Services;
using ModaApp.Common.Utilities;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class SignInHandler(IUserRepository userRepository, IAccountingService accountingService)
    : IRequestHandler<SignInRequest, OperationResult<AuthenticationResponse>>
{
    public async Task<OperationResult<AuthenticationResponse>> Handle(SignInRequest request, CancellationToken cancellationToken)
    {
        var hash = SecurityUtility.GetSha256Hash(request.Password);
        var user = await userRepository.FindByUserNamePasswordAsync(request.UserName, hash, cancellationToken);
        if (user is null)
            return ErrorModel.Create("InvalidCredentials", "نام کاربری یا رمز عبور نادرست است");

        if (!user.IsActive)
            return ErrorModel.Create("UserInactive", "حساب کاربری غیرفعال است");

        if (!user.LoginPermission)
            return ErrorModel.Create("LoginDenied", "ورود به این حساب مجاز نیست");

        user.RecordSuccessfulLogin();

        var session = await accountingService.CreateSessionAsync(user, cancellationToken);
        if (!session.IsSuccess || session.Result is null)
            return ErrorModel.Create("TokenError", "صدور توکن با خطا مواجه شد");

        var t = session.Result;
        return Map(t);
    }

    private static OperationResult<AuthenticationResponse> Map(AccessTokenResponse t)
        => new AuthenticationResponse(t.AccessToken, t.RefreshToken, t.TokenType, t.ExpiresIn);
}
