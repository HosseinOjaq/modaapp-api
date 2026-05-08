using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.UserAddresses.Commands;

public sealed class UpdateUserAddressValidator : AbstractValidator<UpdateUserAddressRequest>
{
    public UpdateUserAddressValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage(ValidationMessages.TitleRequired);
        RuleFor(x => x.Address).NotEmpty().WithMessage(ValidationMessages.NameRequired);
        RuleFor(x => x.Postalcode).NotEmpty().WithMessage(ValidationMessages.NameRequired);
    }
}
