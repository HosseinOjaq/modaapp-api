using FluentValidation;
using ModaApp.Application.Common.Messages;

namespace ModaApp.Application.Features.ProductFiles.Commands;

public sealed class UpdateProductFileValidator : AbstractValidator<UpdateProductFileRequest>
{
    public UpdateProductFileValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);
    }
}
