using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductVariants.Queries;

public sealed class GetAllProductVariantHandler(IProductVariantRepository variantRepository, IProductVariantMapperService mapper)
    : IRequestHandler<GetAllProductVariantRequest, OperationResult<PagedResult<GetAllProductVariantResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductVariantResponse>>> Handle(GetAllProductVariantRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await variantRepository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
