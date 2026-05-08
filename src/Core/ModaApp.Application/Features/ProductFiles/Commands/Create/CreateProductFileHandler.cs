using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductFiles.Commands;

public sealed class CreateProductFileHandler(IUnitOfWork uow, IProductFileRepository repository)
    : IRequestHandler<CreateProductFileRequest, OperationResult<CreateProductFileResponse>>
{
    public async Task<OperationResult<CreateProductFileResponse>> Handle(CreateProductFileRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductFile.Create(request.ProductId, request.FileName.Trim(), request.MainPicture);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateProductFileResponse>.Fail();

        return new CreateProductFileResponse { Id = entity.Id };
    }
}
