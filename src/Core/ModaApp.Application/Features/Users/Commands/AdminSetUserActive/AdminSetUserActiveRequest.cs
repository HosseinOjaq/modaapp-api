namespace ModaApp.Application.Features.Users.Commands;

public sealed record AdminSetUserActiveRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public bool IsActive { get; init; }
}
