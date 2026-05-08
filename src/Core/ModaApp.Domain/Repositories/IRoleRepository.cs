using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Roles;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IRoleRepository
{
    Task<PagedResult<Role>> GetAllAsync(GetAllRoleRequestDto request);
    ValueTask<Role?> FindAsync(int id);
    Task<Role?> GetAsNoTrackingAsync(int id);
    void Add(Role entity);
    void Delete(Role entity);
    Task<bool> AnyAsync(Expression<Func<Role, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> HasAssignmentsAsync(int roleId, CancellationToken cancellationToken = default);
    Task<Role?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
}
