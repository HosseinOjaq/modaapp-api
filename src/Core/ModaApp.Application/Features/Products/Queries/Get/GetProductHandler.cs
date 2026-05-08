using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Products.Queries;

public sealed class GetProductHandler(IProductRepository productRepository, IProductMapperService mapper)
    : IRequestHandler<GetProductRequest, OperationResult<GetProductResponse?>>
{
    public async Task<OperationResult<GetProductResponse?>> Handle(GetProductRequest request, CancellationToken cancellationToken)
    {
        var entity = await productRepository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
