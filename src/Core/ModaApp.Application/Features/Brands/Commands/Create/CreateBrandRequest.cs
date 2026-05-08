namespace ModaApp.Application.Features.Brands.Commands;

public record CreateBrandRequest : IRequest<OperationResult<CreateBrandResponse>>
{
    public string Title { get; init; } = default!;
    public int CategoryId { get; init; }
}
