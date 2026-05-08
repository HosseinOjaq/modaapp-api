using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductRatings.Commands;

public sealed class CreateProductRatingValidator : AbstractValidator<CreateProductRatingRequest>
{
    public CreateProductRatingValidator(IProductRepository productRepository, IUserRepository userRepository)
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage(ValidationMessages.RatingOutOfRange);

        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.ProductNotFound);

        RuleFor(x => x.UserId)
            .MustAsync(async (id, ct) => await userRepository.FindAsync(id, ct) is not null)
            .WithMessage(ValidationMessages.UserNotFound);
    }
}
