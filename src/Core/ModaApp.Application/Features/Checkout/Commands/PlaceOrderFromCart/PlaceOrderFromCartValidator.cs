using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.Checkout.Commands;

public sealed class PlaceOrderFromCartValidator : AbstractValidator<PlaceOrderFromCartRequest>
{
    public PlaceOrderFromCartValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
    }
}
