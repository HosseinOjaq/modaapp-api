namespace ModaApp.Application.Features.ProductTags.Queries;

public record GetProductTagRequest : IRequest<OperationResult<GetProductTagResponse?>>
{
    public int Id { get; init; }
}
