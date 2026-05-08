using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Account.Commands;
using ModaApp.Application.Features.Account.Queries;
using ModaApp.Common.Enums;
using ModaApp.Application.Models.Dtos;
using ModaApp.Common.Extensions;
using ModaApp.Common.Models;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>ورود، ثبت‌نام، پروفایل، تغییر رمز، خروج و بازیابی رمز عبور.</summary>
[ApiVersion("1")]
[NoPermission]
public sealed class AccountController(ISender mediator) : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("sign-in")]
    public async Task<ApiResult<AuthenticationResponse>> SignIn([FromBody] SignInRequest request)
        => await mediator.Send(request);

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ApiResult<AuthenticationResponse>> Register([FromBody] RegisterRequest request)
        => await mediator.Send(request);

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<ApiResult<AuthenticationResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        => await mediator.Send(request);

    [AllowAnonymous]
    [HttpPost("forgot-password/options")]
    public async Task<ApiResult<List<ForgetPasswordOptionDto>>> ForgotPasswordOptions([FromBody] GetForgetPasswordOptionsRequest request)
        => await mediator.Send(request);

    [AllowAnonymous]
    [HttpPost("forgot-password/send-otp")]
    public async Task<ApiResult> ForgotPasswordSendOtp([FromBody] SendForgotPasswordOtpRequest request)
        => await mediator.Send(request);

    [AllowAnonymous]
    [HttpPost("forgot-password/reset")]
    public async Task<ApiResult> ForgotPasswordReset([FromBody] ResetPasswordWithOtpRequest request)
        => await mediator.Send(request);

    [Authorize]
    [HttpGet("profile")]
    public async Task<ApiResult<ProfileResponse>> GetProfile()
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedProfile();

        return await mediator.Send(new GetProfileRequest(userId));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ApiResult> UpdateProfile([FromBody] UpdateProfileBody body)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedVoid();

        return await mediator.Send(new UpdateProfileRequest
        {
            UserId = userId,
            FirstName = body.FirstName,
            LastName = body.LastName,
            Gender = body.Gender
        });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ApiResult> ChangePassword([FromBody] ChangePasswordBody body)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedVoid();

        return await mediator.Send(new ChangePasswordRequest
        {
            UserId = userId,
            CurrentPassword = body.CurrentPassword,
            NewPassword = body.NewPassword
        });
    }

    [Authorize]
    [HttpPost("sign-out")]
    public async Task<ApiResult> SignOutAccount()
    {
        var auth = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(auth))
            return new ApiResult(false, OperationStatusCode.BadRequest, ErrorModel.Create("MissingToken", "توکن ارسال نشده است"));

        var token = auth.Replace("Bearer ", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
        if (string.IsNullOrEmpty(token))
            return new ApiResult(false, OperationStatusCode.BadRequest, ErrorModel.Create("MissingToken", "توکن ارسال نشده است"));

        return await mediator.Send(new LogoutRequest { AccessToken = token });
    }

    private static readonly ErrorModel UnauthorizedMessage =
        ErrorModel.Create("Unauthorized", OperationStatusCode.UnAuthorized.ToDisplay());

    private int? RequireUserId()
    {
        var id = User.Identity?.GetUserId<int>();
        return id is > 0 ? id : null;
    }

    private static ApiResult<ProfileResponse> UnauthorizedProfile()
        => new(false, OperationStatusCode.UnAuthorized, default, UnauthorizedMessage);

    private static ApiResult UnauthorizedVoid()
        => new(false, OperationStatusCode.UnAuthorized, UnauthorizedMessage);
}

public sealed class UpdateProfileBody
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public GenderType? Gender { get; set; }
}

public sealed class ChangePasswordBody
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
