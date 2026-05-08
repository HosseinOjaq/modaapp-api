using ModaApp.Domain.Dtos.ProductRatings;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductRatings.Queries;

public sealed class GetAllProductRatingHandler(IProductRatingRepository repository)
    : IRequestHandler<GetAllProductRatingRequest, OperationResult<PagedResult<GetAllProductRatingResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductRatingResponse>>> Handle(GetAllProductRatingRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllProductRatingRequestDto
        {
            ProductId = request.ProductId,
            UserId = request.UserId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllProductRatingResponse
        {
            Id = x.Id,
            ProductId = x.ProductId,
            UserId = x.UserId,
            Rating = x.Rating
        }).ToList();

        return PagedResult<GetAllProductRatingResponse>.Create(items, page);
    }
}
