using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductColors.Commands;

public sealed class CreateProductColorHandler(IUnitOfWork uow, IProductColorRepository repository)
    : IRequestHandler<CreateProductColorRequest, OperationResult<CreateProductColorResponse>>
{
    public async Task<OperationResult<CreateProductColorResponse>> Handle(CreateProductColorRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductColor.Create(request.Title.Trim());
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductColorResponse>.Fail();

        return new CreateProductColorResponse { Id = entity.Id };
    }
}
