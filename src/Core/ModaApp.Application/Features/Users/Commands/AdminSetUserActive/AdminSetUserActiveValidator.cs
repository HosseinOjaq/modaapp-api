using FluentValidation;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminSetUserActiveValidator : AbstractValidator<AdminSetUserActiveRequest>
{
    public AdminSetUserActiveValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
