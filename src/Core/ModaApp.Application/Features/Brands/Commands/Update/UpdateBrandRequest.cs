namespace ModaApp.Application.Features.Brands.Commands;

public record UpdateBrandRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public int CategoryId { get; init; }
}
