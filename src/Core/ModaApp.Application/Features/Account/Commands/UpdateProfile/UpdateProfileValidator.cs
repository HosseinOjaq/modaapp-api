using FluentValidation;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class UpdateProfileValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}
