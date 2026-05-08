using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.UserAddresses;

public record GetAllUserAddressRequestDto
{
    public int? UserId { get; init; }
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
