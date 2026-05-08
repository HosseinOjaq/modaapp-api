using FluentValidation;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class ResetPasswordWithOtpValidator : AbstractValidator<ResetPasswordWithOtpRequest>
{
    public ResetPasswordWithOtpValidator()
    {
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.Otp).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).MaximumLength(256);
    }
}
