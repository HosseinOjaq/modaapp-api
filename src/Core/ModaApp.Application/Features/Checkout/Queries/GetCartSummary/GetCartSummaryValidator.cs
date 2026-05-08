using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.Checkout.Queries;

public sealed class GetCartSummaryValidator : AbstractValidator<GetCartSummaryRequest>
{
    public GetCartSummaryValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
    }
}
