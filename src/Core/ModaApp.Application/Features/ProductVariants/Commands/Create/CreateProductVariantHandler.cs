using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductVariants.Commands;

public sealed class CreateProductVariantHandler(IUnitOfWork uow, IProductVariantRepository variantRepository)
    : IRequestHandler<CreateProductVariantRequest, OperationResult<CreateProductVariantResponse>>
{
    public async Task<OperationResult<CreateProductVariantResponse>> Handle(CreateProductVariantRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductVariant.Create(
            request.ProductId,
            request.ProductSizeId,
            request.ProductColorId,
            request.Price,
            request.Count);

        variantRepository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductVariantResponse>.Fail();

        return new CreateProductVariantResponse { Id = entity.Id };
    }
}
