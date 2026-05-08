using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.RolePermissions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class RolePermissionRepository(ModaAppDbContext context) : IRolePermissionRepository
{
    public async Task<PagedResult<RolePermission>> GetAllAsync(GetAllRolePermissionRequestDto request)
    {
        var query = context.RolePermission.AsQueryable();

        if (request.RoleId.HasValue)
            query = query.Where(x => x.RoleId == request.RoleId.Value);

        if (request.PermissionId.HasValue)
            query = query.Where(x => x.PermissionId == request.PermissionId.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.RoleId)
            .ThenBy(x => x.PermissionId)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<RolePermission?> FindAsync(int id)
        => await context.RolePermission.FindAsync(id);

    public void Add(RolePermission entity) => context.RolePermission.Add(entity);

    public void Delete(RolePermission entity) => context.RolePermission.Remove(entity);

    public async Task<RolePermission?> GetAsNoTrackingAsync(int id)
        => await context.RolePermission.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<RolePermission, bool>> expression, CancellationToken cancellationToken = default)
        => await context.RolePermission.AnyAsync(expression, cancellationToken);
}
