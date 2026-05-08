namespace ModaApp.Application.Features.Account.Commands;

public sealed record ChangePasswordRequest : IRequest<OperationResult>
{
    public int UserId { get; init; }
    public string CurrentPassword { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
