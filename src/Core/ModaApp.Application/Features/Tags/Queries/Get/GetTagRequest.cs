namespace ModaApp.Application.Features.Tags.Queries;

public record GetTagRequest : IRequest<OperationResult<GetTagResponse?>>
{
    public int Id { get; init; }
}
