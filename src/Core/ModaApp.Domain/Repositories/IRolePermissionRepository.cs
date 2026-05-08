using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.RolePermissions;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IRolePermissionRepository
{
    Task<PagedResult<RolePermission>> GetAllAsync(GetAllRolePermissionRequestDto request);
    ValueTask<RolePermission?> FindAsync(int id);
    Task<RolePermission?> GetAsNoTrackingAsync(int id);
    void Add(RolePermission entity);
    void Delete(RolePermission entity);
    Task<bool> AnyAsync(Expression<Func<RolePermission, bool>> expression, CancellationToken cancellationToken = default);
}
