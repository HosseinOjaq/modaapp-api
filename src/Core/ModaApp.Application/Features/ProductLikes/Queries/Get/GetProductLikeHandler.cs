using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductLikes.Queries;

public sealed class GetProductLikeHandler(IProductLikeRepository repository)
    : IRequestHandler<GetProductLikeRequest, OperationResult<GetProductLikeResponse?>>
{
    public async Task<OperationResult<GetProductLikeResponse?>> Handle(GetProductLikeRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetProductLikeResponse
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            UserId = entity.UserId
        };
    }
}
