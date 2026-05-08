using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductFiles.Queries;

public sealed class GetProductFileHandler(IProductFileRepository repository)
    : IRequestHandler<GetProductFileRequest, OperationResult<GetProductFileResponse?>>
{
    public async Task<OperationResult<GetProductFileResponse?>> Handle(GetProductFileRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetProductFileResponse
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            FileName = entity.FileName,
            MainPicture = entity.MainPicture
        };
    }
}
