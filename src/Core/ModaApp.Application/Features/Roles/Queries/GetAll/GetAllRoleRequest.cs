namespace ModaApp.Application.Features.Roles.Queries;

public record GetAllRoleRequest : IRequest<OperationResult<PagedResult<GetAllRoleResponse>>>
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
