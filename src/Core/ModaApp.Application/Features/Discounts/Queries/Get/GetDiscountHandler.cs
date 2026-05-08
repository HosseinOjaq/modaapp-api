using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Discounts.Queries;

public sealed class GetDiscountHandler(IDiscountRepository discountRepository, IDiscountMapperService mapper)
    : IRequestHandler<GetDiscountRequest, OperationResult<GetDiscountResponse?>>
{
    public async Task<OperationResult<GetDiscountResponse?>> Handle(GetDiscountRequest request, CancellationToken cancellationToken)
    {
        var entity = await discountRepository.GetAsNoTrackingWithTargetsAsync(request.Id, cancellationToken);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
