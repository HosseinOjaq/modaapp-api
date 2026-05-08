using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Payments.Commands;

public sealed class CreatePaymentValidator : AbstractValidator<CreatePaymentRequest>
{
    public CreatePaymentValidator(IOrderRepository orderRepository)
    {
        RuleFor(x => x.OrderId)
            .MustAsync(async (id, ct) => await orderRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.OrderNotFound);
    }
}
