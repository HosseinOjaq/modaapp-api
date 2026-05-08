using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.UserRoles;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class UserRoleRepository(ModaAppDbContext context) : IUserRoleRepository
{
    public async Task<PagedResult<UserRole>> GetAllAsync(GetAllUserRoleRequestDto request)
    {
        var query = context.UserRole.AsQueryable();

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (request.RoleId.HasValue)
            query = query.Where(x => x.RoleId == request.RoleId.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<UserRole?> FindAsync(int id)
        => await context.UserRole.FindAsync(id);

    public void Add(UserRole entity) => context.UserRole.Add(entity);

    public void Delete(UserRole entity) => context.UserRole.Remove(entity);

    public async Task<UserRole?> GetAsNoTrackingAsync(int id)
        => await context.UserRole.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<UserRole, bool>> expression, CancellationToken cancellationToken = default)
        => await context.UserRole.AnyAsync(expression, cancellationToken);
}
