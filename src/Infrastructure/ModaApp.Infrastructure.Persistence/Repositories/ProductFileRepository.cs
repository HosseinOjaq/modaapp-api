using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductFiles;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductFileRepository(ModaAppDbContext context) : IProductFileRepository
{
    public async Task<PagedResult<ProductFile>> GetAllAsync(GetAllProductFileRequestDto request)
    {
        var query = context.ProductFile.AsQueryable();

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        if (!string.IsNullOrWhiteSpace(request.FileName))
            query = query.Where(x => x.FileName.Contains(request.FileName));

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductFile?> FindAsync(int id)
        => await context.ProductFile.FindAsync(id);

    public void Add(ProductFile entity) => context.ProductFile.Add(entity);

    public void Delete(ProductFile entity) => context.ProductFile.Remove(entity);

    public async Task<ProductFile?> GetAsNoTrackingAsync(int id)
        => await context.ProductFile.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductFile, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductFile.AnyAsync(expression, cancellationToken);
}
