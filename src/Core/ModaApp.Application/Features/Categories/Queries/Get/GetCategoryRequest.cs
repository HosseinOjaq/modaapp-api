namespace ModaApp.Application.Features.Categories.Queries;

public record GetCategoryRequest : IRequest<OperationResult<GetCategoryResponse?>>
{
    public int Id { get; init; }
}
