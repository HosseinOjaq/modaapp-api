namespace ModaApp.Application.Features.Categories.Queries;

public record GetCategoryResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public int? ParentCategoryId { get; init; }
}
