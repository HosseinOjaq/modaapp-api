using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductTags.Queries;

public sealed class GetProductTagHandler(IProductTagRepository repository)
    : IRequestHandler<GetProductTagRequest, OperationResult<GetProductTagResponse?>>
{
    public async Task<OperationResult<GetProductTagResponse?>> Handle(GetProductTagRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetProductTagResponse
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            TagId = entity.TagId
        };
    }
}
