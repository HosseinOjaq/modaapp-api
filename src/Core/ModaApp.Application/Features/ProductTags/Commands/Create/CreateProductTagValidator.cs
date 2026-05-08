using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductTags.Commands;

public sealed class CreateProductTagValidator : AbstractValidator<CreateProductTagRequest>
{
    public CreateProductTagValidator(
        IProductRepository productRepository,
        ITagRepository tagRepository,
        IProductTagRepository productTagRepository)
    {
        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.ProductNotFound);

        RuleFor(x => x.TagId)
            .MustAsync(async (id, ct) => await tagRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
                !await productTagRepository.AnyAsync(t => t.ProductId == req.ProductId && t.TagId == req.TagId, ct))
            .WithMessage(ValidationMessages.DuplicateProductTag);
    }
}
