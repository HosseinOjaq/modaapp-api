using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Brands.Commands;

public sealed class CreateBrandHandler(IUnitOfWork uow, IBrandRepository brandRepository)
    : IRequestHandler<CreateBrandRequest, OperationResult<CreateBrandResponse>>
{
    public async Task<OperationResult<CreateBrandResponse>> Handle(CreateBrandRequest request, CancellationToken cancellationToken)
    {
        var entity = Brand.Create(request.Title.Trim(), request.CategoryId);
        brandRepository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateBrandResponse>.Fail();

        return new CreateBrandResponse { Id = entity.Id };
    }
}
