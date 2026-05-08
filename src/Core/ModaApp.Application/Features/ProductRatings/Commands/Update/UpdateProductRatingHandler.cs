using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductRatings.Commands;

public sealed class UpdateProductRatingHandler(IUnitOfWork uow, IProductRatingRepository repository)
    : IRequestHandler<UpdateProductRatingRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateProductRatingRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.Rating);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
