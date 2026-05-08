namespace ModaApp.Application.Features.Categories.Commands;

public record UpdateCategoryRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public int? ParentCategoryId { get; init; }
}
