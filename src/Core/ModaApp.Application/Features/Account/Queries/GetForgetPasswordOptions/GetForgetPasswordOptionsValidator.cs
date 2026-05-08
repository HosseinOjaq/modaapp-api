using FluentValidation;

namespace ModaApp.Application.Features.Account.Queries;

public sealed class GetForgetPasswordOptionsValidator : AbstractValidator<GetForgetPasswordOptionsRequest>
{
    public GetForgetPasswordOptionsValidator()
    {
        RuleFor(x => x.UserName).NotEmpty();
    }
}
