using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductRatings.Queries;

public sealed class GetProductRatingHandler(IProductRatingRepository repository)
    : IRequestHandler<GetProductRatingRequest, OperationResult<GetProductRatingResponse?>>
{
    public async Task<OperationResult<GetProductRatingResponse?>> Handle(GetProductRatingRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetProductRatingResponse
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            UserId = entity.UserId,
            Rating = entity.Rating
        };
    }
}
