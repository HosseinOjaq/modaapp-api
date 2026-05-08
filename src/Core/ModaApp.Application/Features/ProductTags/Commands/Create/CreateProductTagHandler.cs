using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductTags.Commands;

public sealed class CreateProductTagHandler(IUnitOfWork uow, IProductTagRepository repository)
    : IRequestHandler<CreateProductTagRequest, OperationResult<CreateProductTagResponse>>
{
    public async Task<OperationResult<CreateProductTagResponse>> Handle(CreateProductTagRequest request, CancellationToken cancellationToken)
    {
        var entity = global::ModaApp.Domain.Entities.ProductTags.Create(request.ProductId, request.TagId);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductTagResponse>.Fail();

        return new CreateProductTagResponse { Id = entity.Id };
    }
}
