using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Brands.Queries;

public sealed class GetAllBrandHandler(IBrandRepository brandRepository, IBrandMapperService mapper)
    : IRequestHandler<GetAllBrandRequest, OperationResult<PagedResult<GetAllBrandResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllBrandResponse>>> Handle(GetAllBrandRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await brandRepository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
