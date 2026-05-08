using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Roles;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class RoleRepository(ModaAppDbContext context) : IRoleRepository
{
    public async Task<PagedResult<Role>> GetAllAsync(GetAllRoleRequestDto request)
    {
        var query = context.Role.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Title)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Role?> FindAsync(int id)
        => await context.Role.FindAsync(id);

    public void Add(Role entity) => context.Role.Add(entity);

    public void Delete(Role entity) => context.Role.Remove(entity);

    public async Task<Role?> GetAsNoTrackingAsync(int id)
        => await context.Role.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Role, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Role.AnyAsync(expression, cancellationToken);

    public async Task<Role?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
        => await context.Role.AsNoTracking().FirstOrDefaultAsync(r => r.Title == title, cancellationToken);

    public async Task<bool> HasAssignmentsAsync(int roleId, CancellationToken cancellationToken = default)
    {
        return await context.UserRole.AnyAsync(u => u.RoleId == roleId, cancellationToken)
               || await context.RolePermission.AnyAsync(r => r.RoleId == roleId, cancellationToken);
    }
}
