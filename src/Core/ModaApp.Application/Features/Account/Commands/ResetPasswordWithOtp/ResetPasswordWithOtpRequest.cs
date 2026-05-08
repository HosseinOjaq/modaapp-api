using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record ResetPasswordWithOtpRequest : IRequest<OperationResult>
{
    public string UserName { get; init; } = string.Empty;
    public ForgetPasswordOptionType Channel { get; init; }
    public string Otp { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
