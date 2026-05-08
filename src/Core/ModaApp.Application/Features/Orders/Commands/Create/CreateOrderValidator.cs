using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.UserId)
            .MustAsync(async (id, ct) => await userRepository.FindAsync(id, ct) is not null)
            .WithMessage(ValidationMessages.UserNotFound);
    }
}
