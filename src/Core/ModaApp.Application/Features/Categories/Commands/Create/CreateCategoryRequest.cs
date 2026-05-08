namespace ModaApp.Application.Features.Categories.Commands;

public record CreateCategoryRequest : IRequest<OperationResult<CreateCategoryResponse>>
{
    public string Name { get; init; } = default!;
    public int? ParentCategoryId { get; init; }
}
