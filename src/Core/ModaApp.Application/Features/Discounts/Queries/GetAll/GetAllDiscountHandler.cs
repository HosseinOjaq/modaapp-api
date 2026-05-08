using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Discounts.Queries;

public sealed class GetAllDiscountHandler(IDiscountRepository discountRepository, IDiscountMapperService mapper)
    : IRequestHandler<GetAllDiscountRequest, OperationResult<PagedResult<GetAllDiscountResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllDiscountResponse>>> Handle(GetAllDiscountRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await discountRepository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
