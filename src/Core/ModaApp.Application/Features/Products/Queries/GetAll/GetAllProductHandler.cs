using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Products.Queries;

public sealed class GetAllProductHandler(IProductRepository productRepository, IProductMapperService mapper)
    : IRequestHandler<GetAllProductRequest, OperationResult<PagedResult<GetAllProductResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductResponse>>> Handle(GetAllProductRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await productRepository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
