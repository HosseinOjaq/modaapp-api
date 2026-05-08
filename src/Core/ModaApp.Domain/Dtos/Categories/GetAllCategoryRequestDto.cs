using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Categories;

public record GetAllCategoryRequestDto
{
    public string? Name { get; init; }
    public int? ParentCategoryId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
