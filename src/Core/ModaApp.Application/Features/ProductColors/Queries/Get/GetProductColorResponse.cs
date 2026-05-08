namespace ModaApp.Application.Features.ProductColors.Queries;

public record GetProductColorResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
}
