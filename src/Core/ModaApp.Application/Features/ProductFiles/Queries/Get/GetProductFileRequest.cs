namespace ModaApp.Application.Features.ProductFiles.Queries;

public record GetProductFileRequest : IRequest<OperationResult<GetProductFileResponse?>>
{
    public int Id { get; init; }
}
