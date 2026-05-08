using ModaApp.Domain.Dtos.ProductFiles;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductFiles.Queries;

public sealed class GetAllProductFileHandler(IProductFileRepository repository)
    : IRequestHandler<GetAllProductFileRequest, OperationResult<PagedResult<GetAllProductFileResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductFileResponse>>> Handle(GetAllProductFileRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllProductFileRequestDto
        {
            ProductId = request.ProductId,
            FileName = request.FileName,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllProductFileResponse
        {
            Id = x.Id,
            ProductId = x.ProductId,
            FileName = x.FileName,
            MainPicture = x.MainPicture
        }).ToList();

        return PagedResult<GetAllProductFileResponse>.Create(items, page);
    }
}
