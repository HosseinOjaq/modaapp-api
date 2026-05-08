using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.ShoppingItems.Commands;

public sealed class UpsertCartItemValidator : AbstractValidator<UpsertCartItemRequest>
{
    public UpsertCartItemValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
        RuleFor(x => x.ProductVariantId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.InvalidId);
    }
}
