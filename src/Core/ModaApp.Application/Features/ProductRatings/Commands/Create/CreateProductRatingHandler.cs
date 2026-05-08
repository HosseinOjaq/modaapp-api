using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductRatings.Commands;

public sealed class CreateProductRatingHandler(IUnitOfWork uow, IProductRatingRepository repository)
    : IRequestHandler<CreateProductRatingRequest, OperationResult<CreateProductRatingResponse>>
{
    public async Task<OperationResult<CreateProductRatingResponse>> Handle(CreateProductRatingRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductRating.Create(request.ProductId, request.UserId, request.Rating);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductRatingResponse>.Fail();

        return new CreateProductRatingResponse { Id = entity.Id };
    }
}
