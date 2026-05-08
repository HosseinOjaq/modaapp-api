using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductFiles.Commands;

public sealed class UpdateProductFileHandler(IUnitOfWork uow, IProductFileRepository repository)
    : IRequestHandler<UpdateProductFileRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateProductFileRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.FileName.Trim(), request.MainPicture);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
