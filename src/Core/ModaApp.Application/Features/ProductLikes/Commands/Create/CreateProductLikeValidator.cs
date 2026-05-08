using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductLikes.Commands;

public sealed class CreateProductLikeValidator : AbstractValidator<CreateProductLikeRequest>
{
    public CreateProductLikeValidator(
        IProductRepository productRepository,
        IUserRepository userRepository,
        IProductLikeRepository productLikeRepository)
    {
        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.ProductNotFound);

        RuleFor(x => x.UserId)
            .MustAsync(async (id, ct) => await userRepository.FindAsync(id, ct) is not null)
            .WithMessage(ValidationMessages.UserNotFound);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
                !await productLikeRepository.AnyAsync(l => l.ProductId == req.ProductId && l.UserId == req.UserId, ct))
            .WithMessage(ValidationMessages.DuplicateProductLike);
    }
}
