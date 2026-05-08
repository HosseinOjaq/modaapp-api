using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserAddresses.Commands;

public sealed class CreateUserAddressValidator : AbstractValidator<CreateUserAddressRequest>
{
    public CreateUserAddressValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage(ValidationMessages.TitleRequired);
        RuleFor(x => x.Address).NotEmpty().WithMessage(ValidationMessages.NameRequired);
        RuleFor(x => x.Postalcode).NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.UserId)
            .MustAsync(async (id, ct) => await userRepository.FindAsync(id, ct) is not null)
            .WithMessage(ValidationMessages.UserNotFound);
    }
}
