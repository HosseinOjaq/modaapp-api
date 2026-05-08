using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Permissions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class PermissionCatalogRepository(ModaAppDbContext context) : IPermissionCatalogRepository
{
    public async Task<PagedResult<Permission>> GetAllAsync(GetAllPermissionCatalogRequestDto request)
    {
        var query = context.Permission.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async Task<Permission?> GetAsNoTrackingAsync(PermissionType id)
        => await context.Permission.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
}
