using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductFiles.Commands;

public sealed class CreateProductFileValidator : AbstractValidator<CreateProductFileRequest>
{
    public CreateProductFileValidator(IProductRepository productRepository)
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.ProductNotFound);
    }
}
