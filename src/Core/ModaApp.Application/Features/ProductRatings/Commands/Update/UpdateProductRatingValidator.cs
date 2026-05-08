using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.ProductRatings.Commands;

public sealed class UpdateProductRatingValidator : AbstractValidator<UpdateProductRatingRequest>
{
    public UpdateProductRatingValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage(ValidationMessages.RatingOutOfRange);
    }
}
