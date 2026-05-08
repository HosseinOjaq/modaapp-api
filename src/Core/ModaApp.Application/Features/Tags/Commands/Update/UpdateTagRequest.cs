namespace ModaApp.Application.Features.Tags.Commands;

public record UpdateTagRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public bool IsActive { get; init; }
}
