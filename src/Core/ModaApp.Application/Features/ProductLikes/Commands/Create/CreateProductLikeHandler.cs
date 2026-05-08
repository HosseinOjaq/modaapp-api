using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductLikes.Commands;

public sealed class CreateProductLikeHandler(IUnitOfWork uow, IProductLikeRepository repository)
    : IRequestHandler<CreateProductLikeRequest, OperationResult<CreateProductLikeResponse>>
{
    public async Task<OperationResult<CreateProductLikeResponse>> Handle(CreateProductLikeRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductLike.Create(request.ProductId, request.UserId);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductLikeResponse>.Fail();

        return new CreateProductLikeResponse { Id = entity.Id };
    }
}
