using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Products.Commands;

public sealed class UpdateProductHandler(IUnitOfWork uow, IProductRepository productRepository)
    : IRequestHandler<UpdateProductRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var entity = await productRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(
            request.Title.Trim(),
            request.Description.Trim(),
            request.ShippingTime.Trim(),
            request.CategoryId,
            request.BrandId,
            request.Active);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
