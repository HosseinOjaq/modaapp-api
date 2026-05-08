namespace ModaApp.Application.Features.Categories.Commands;

public record DeleteCategoryRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
