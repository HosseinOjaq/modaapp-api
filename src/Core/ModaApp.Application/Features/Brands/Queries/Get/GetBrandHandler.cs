using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Brands.Queries;

public sealed class GetBrandHandler(IBrandRepository brandRepository, IBrandMapperService mapper)
    : IRequestHandler<GetBrandRequest, OperationResult<GetBrandResponse?>>
{
    public async Task<OperationResult<GetBrandResponse?>> Handle(GetBrandRequest request, CancellationToken cancellationToken)
    {
        var entity = await brandRepository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
