using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductColors.Commands;

public sealed class CreateProductColorValidator : AbstractValidator<CreateProductColorRequest>
{
    public CreateProductColorValidator(IProductColorRepository repository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MustAsync(async (title, ct) =>
                !await repository.AnyAsync(t => t.Title == title.Trim(), ct))
            .WithMessage(ValidationMessages.DuplicateTitle);
    }
}
