namespace ModaApp.Application.Features.Tags.Queries;

public record GetTagResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public bool IsActive { get; init; }
}
