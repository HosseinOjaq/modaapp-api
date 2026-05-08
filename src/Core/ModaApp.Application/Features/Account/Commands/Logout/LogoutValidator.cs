using FluentValidation;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class LogoutValidator : AbstractValidator<LogoutRequest>
{
    public LogoutValidator()
    {
        RuleFor(x => x.AccessToken).NotEmpty();
    }
}
