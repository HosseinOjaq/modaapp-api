using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductColors.Queries;

public sealed class GetAllProductColorHandler(IProductColorRepository repository, IProductColorMapperService mapper)
    : IRequestHandler<GetAllProductColorRequest, OperationResult<PagedResult<GetAllProductColorResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductColorResponse>>> Handle(GetAllProductColorRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await repository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
