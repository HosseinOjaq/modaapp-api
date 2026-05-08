using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductSizes.Commands;

public sealed class CreateProductSizeHandler(IUnitOfWork uow, IProductSizeRepository repository)
    : IRequestHandler<CreateProductSizeRequest, OperationResult<CreateProductSizeResponse>>
{
    public async Task<OperationResult<CreateProductSizeResponse>> Handle(CreateProductSizeRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductSize.Create(request.Title.Trim());
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductSizeResponse>.Fail();

        return new CreateProductSizeResponse { Id = entity.Id };
    }
}
