using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductColors.Commands;

public sealed class UpdateProductColorValidator : AbstractValidator<UpdateProductColorRequest>
{
    public UpdateProductColorValidator(IProductColorRepository repository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await repository.AnyAsync(t => t.Id != req.Id && t.Title == req.Title.Trim(), ct))
                ctx.AddFailure(ValidationMessages.DuplicateTitle);
        });
    }
}
