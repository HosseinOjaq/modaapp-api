using FluentValidation;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminResetUserPasswordValidator : AbstractValidator<AdminResetUserPasswordRequest>
{
    public AdminResetUserPasswordValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).MaximumLength(256);
    }
}
