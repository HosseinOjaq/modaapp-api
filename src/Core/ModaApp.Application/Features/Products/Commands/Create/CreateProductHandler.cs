using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Products.Commands;

public sealed class CreateProductHandler(IUnitOfWork uow, IProductRepository productRepository)
    : IRequestHandler<CreateProductRequest, OperationResult<CreateProductResponse>>
{
    public async Task<OperationResult<CreateProductResponse>> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var entity = Product.Create(
            request.Title.Trim(),
            request.Description.Trim(),
            request.ShippingTime.Trim(),
            request.CategoryId,
            request.BrandId,
            request.Active);

        productRepository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductResponse>.Fail();

        return new CreateProductResponse { Id = entity.Id };
    }
}
