using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.ProductVariants.Queries;

public sealed class GetProductVariantHandler(IProductVariantRepository variantRepository, IProductVariantMapperService mapper)
    : IRequestHandler<GetProductVariantRequest, OperationResult<GetProductVariantResponse?>>
{
    public async Task<OperationResult<GetProductVariantResponse?>> Handle(GetProductVariantRequest request, CancellationToken cancellationToken)
    {
        var entity = await variantRepository.GetAsNoTrackingWithDetailsAsync(request.Id, cancellationToken);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
