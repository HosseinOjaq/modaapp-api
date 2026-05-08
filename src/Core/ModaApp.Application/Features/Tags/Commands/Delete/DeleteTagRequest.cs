namespace ModaApp.Application.Features.Tags.Commands;

public record DeleteTagRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
