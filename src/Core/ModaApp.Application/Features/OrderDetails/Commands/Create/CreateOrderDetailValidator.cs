using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.OrderDetails.Commands;

public sealed class CreateOrderDetailValidator : AbstractValidator<CreateOrderDetailRequest>
{
    public CreateOrderDetailValidator(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IProductVariantRepository variantRepository)
    {
        RuleFor(x => x.Count).GreaterThan(0).WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x.OrderId)
            .MustAsync(async (id, ct) => await orderRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.OrderNotFound);

        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.ProductNotFound);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
            {
                if (!req.ProductVariantId.HasValue)
                    return true;

                var v = await variantRepository.GetAsNoTrackingWithProductAsync(req.ProductVariantId.Value, ct);
                return v is not null && v.ProductId == req.ProductId;
            })
            .WithMessage(ValidationMessages.InvalidId);
    }
}
