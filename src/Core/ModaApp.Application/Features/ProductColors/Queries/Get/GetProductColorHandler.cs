using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductColors.Queries;

public sealed class GetProductColorHandler(IProductColorRepository repository, IProductColorMapperService mapper)
    : IRequestHandler<GetProductColorRequest, OperationResult<GetProductColorResponse?>>
{
    public async Task<OperationResult<GetProductColorResponse?>> Handle(GetProductColorRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
