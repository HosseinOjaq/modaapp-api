namespace ModaApp.Application.Features.PageVisits.Commands;

public record DeletePageVisitRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
