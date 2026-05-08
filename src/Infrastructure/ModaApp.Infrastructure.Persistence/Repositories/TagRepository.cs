using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Domain.Dtos.Tags;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class TagRepository(ModaAppDbContext context) : ITagRepository
{
    public async Task<PagedResult<Tag>> GetAllAsync(GetAllTagRequestDto request)
    {
        var tags = context.Tag.AsQueryable();

        if (request.IsActive.HasValue)
            tags = tags.Where(x => x.IsActive == request.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Title))
            tags = tags.Where(x => x.Title.Contains(request.Title));

        return await tags
            .AsNoTracking()
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Tag?> FindAsync(int id)
        => await context.Tag.FindAsync(id);

    public void Add(Tag tag) => context.Tag.Add(tag);

    public void Delete(Tag tag) => context.Tag.Remove(tag);

    public async Task<Tag?> GetAsNoTrackingAsync(int id)
        => await context.Tag.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Tag, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Tag.AnyAsync(expression, cancellationToken);

    public async Task<bool> IsLinkedToProductsAsync(int tagId, CancellationToken cancellationToken = default)
        => await context.ProductTag.AnyAsync(x => x.TagId == tagId, cancellationToken);
}
