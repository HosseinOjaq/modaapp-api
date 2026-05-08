using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductSizes.Queries;

public sealed class GetAllProductSizeHandler(IProductSizeRepository repository, IProductSizeMapperService mapper)
    : IRequestHandler<GetAllProductSizeRequest, OperationResult<PagedResult<GetAllProductSizeResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductSizeResponse>>> Handle(GetAllProductSizeRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await repository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
