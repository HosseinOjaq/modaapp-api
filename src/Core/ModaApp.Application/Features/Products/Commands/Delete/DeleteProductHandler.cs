using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Products.Commands;

public sealed class DeleteProductHandler(IUnitOfWork uow, IProductRepository productRepository)
    : IRequestHandler<DeleteProductRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteProductRequest request, CancellationToken cancellationToken)
    {
        var entity = await productRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await productRepository.HasDependenciesAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.ProductInUse);

        productRepository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
