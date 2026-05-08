namespace ModaApp.Application.Features.ProductTags.Commands;

public record CreateProductTagRequest : IRequest<OperationResult<CreateProductTagResponse>>
{
    public int ProductId { get; init; }
    public int TagId { get; init; }
}
