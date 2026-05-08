using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class CancelOrderValidator : AbstractValidator<CancelOrderRequest>
{
    public CancelOrderValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.Reason).MaximumLength(2000);
        When(
            x => x.Kind == OrderCancellationKind.ByCustomer,
            () => RuleFor(x => x.CustomerUserId)
                .Must(id => id is > 0)
                .WithMessage(ValidationMessages.UserNotFound));
    }
}
