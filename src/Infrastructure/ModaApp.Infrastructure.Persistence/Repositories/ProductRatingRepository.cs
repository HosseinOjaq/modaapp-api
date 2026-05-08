using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductRatings;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductRatingRepository(ModaAppDbContext context) : IProductRatingRepository
{
    public async Task<PagedResult<ProductRating>> GetAllAsync(GetAllProductRatingRequestDto request)
    {
        var query = context.ProductRating.AsQueryable();

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductRating?> FindAsync(int id)
        => await context.ProductRating.FindAsync(id);

    public void Add(ProductRating entity) => context.ProductRating.Add(entity);

    public void Delete(ProductRating entity) => context.ProductRating.Remove(entity);

    public async Task<ProductRating?> GetAsNoTrackingAsync(int id)
        => await context.ProductRating.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductRating, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductRating.AnyAsync(expression, cancellationToken);
}
