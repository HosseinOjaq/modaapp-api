using FluentValidation;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminUpdateUserValidator : AbstractValidator<AdminUpdateUserRequest>
{
    public AdminUpdateUserValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
