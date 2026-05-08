namespace ModaApp.Application.Features.Categories.Queries;

public record GetAllCategoryResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public int? ParentCategoryId { get; init; }
}
