using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductSizes.Queries;

public sealed class GetProductSizeHandler(IProductSizeRepository repository, IProductSizeMapperService mapper)
    : IRequestHandler<GetProductSizeRequest, OperationResult<GetProductSizeResponse?>>
{
    public async Task<OperationResult<GetProductSizeResponse?>> Handle(GetProductSizeRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
