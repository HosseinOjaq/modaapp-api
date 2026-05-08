namespace ModaApp.Application.Features.Users.Commands;

public sealed record AdminResetUserPasswordRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string NewPassword { get; init; } = string.Empty;
}
