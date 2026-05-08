using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Tags;
using ModaApp.Application.Features.Tags.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class TagMapperService : ITagMapperService
{
    public GetAllTagRequestDto Map(GetAllTagRequest model)
        => new()
        {
            Title = model.Title,
            IsActive = model.IsActive,
            Pagination = model.Pagination
        };

    public GetTagResponse Map(Tag model)
        => new()
        {
            Id = model.Id,
            Title = model.Title,
            IsActive = model.IsActive
        };

    public PagedResult<GetAllTagResponse> Map(PagedResult<Tag> model)
    {
        var items = model.Items
            .Select(x => new GetAllTagResponse
            {
                Id = x.Id,
                Title = x.Title,
                IsActive = x.IsActive
            })
            .ToList();

        return PagedResult<GetAllTagResponse>.Create(items, model);
    }
}
