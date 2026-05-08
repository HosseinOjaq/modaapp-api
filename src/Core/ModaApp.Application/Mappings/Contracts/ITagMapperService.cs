using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Tags;
using ModaApp.Application.Features.Tags.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface ITagMapperService
{
    GetTagResponse Map(Tag model);
    PagedResult<GetAllTagResponse> Map(PagedResult<Tag> tags);
    GetAllTagRequestDto Map(GetAllTagRequest model);
}
