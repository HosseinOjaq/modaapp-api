using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.OrderDetails.Commands;

public sealed class UpdateOrderDetailValidator : AbstractValidator<UpdateOrderDetailRequest>
{
    public UpdateOrderDetailValidator()
    {
        RuleFor(x => x.Count).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);
    }
}
