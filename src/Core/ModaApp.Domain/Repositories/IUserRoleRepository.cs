using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.UserRoles;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IUserRoleRepository
{
    Task<PagedResult<UserRole>> GetAllAsync(GetAllUserRoleRequestDto request);
    ValueTask<UserRole?> FindAsync(int id);
    Task<UserRole?> GetAsNoTrackingAsync(int id);
    void Add(UserRole entity);
    void Delete(UserRole entity);
    Task<bool> AnyAsync(Expression<Func<UserRole, bool>> expression, CancellationToken cancellationToken = default);
}
