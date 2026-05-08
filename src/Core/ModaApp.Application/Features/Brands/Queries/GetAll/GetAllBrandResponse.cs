namespace ModaApp.Application.Features.Brands.Queries;

public record GetAllBrandResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public int CategoryId { get; init; }
}
