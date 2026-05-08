using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.Checkout.Commands;

public sealed class RemoveCartLineValidator : AbstractValidator<RemoveCartLineRequest>
{
    public RemoveCartLineValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
        RuleFor(x => x.ShoppingItemId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
    }
}
