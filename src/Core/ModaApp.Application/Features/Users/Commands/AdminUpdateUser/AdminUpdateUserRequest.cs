namespace ModaApp.Application.Features.Users.Commands;

public sealed record AdminUpdateUserRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public bool EmailConfirmed { get; init; }
    public bool PhoneNumberConfirmed { get; init; }
    public bool LoginPermission { get; init; }
    public bool IsActive { get; init; }
    public string? EconomicCode { get; init; }
}
