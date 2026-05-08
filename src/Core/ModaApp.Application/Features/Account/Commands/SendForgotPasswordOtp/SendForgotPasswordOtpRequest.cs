using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Account.Commands;

public sealed record SendForgotPasswordOtpRequest : IRequest<OperationResult>
{
    public string UserName { get; init; } = string.Empty;
    public ForgetPasswordOptionType Channel { get; init; }
}
