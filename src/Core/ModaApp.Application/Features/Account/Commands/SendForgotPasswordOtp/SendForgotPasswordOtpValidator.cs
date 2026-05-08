using FluentValidation;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class SendForgotPasswordOtpValidator : AbstractValidator<SendForgotPasswordOtpRequest>
{
    public SendForgotPasswordOtpValidator()
    {
        RuleFor(x => x.UserName).NotEmpty();
    }
}
