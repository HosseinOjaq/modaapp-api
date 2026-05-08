using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.UserAddresses;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IUserAddressRepository
{
    Task<PagedResult<UserAddress>> GetAllAsync(GetAllUserAddressRequestDto request);
    ValueTask<UserAddress?> FindAsync(int id);
    Task<UserAddress?> GetAsNoTrackingAsync(int id);
    void Add(UserAddress entity);
    void Delete(UserAddress entity);
    Task<bool> AnyAsync(Expression<Func<UserAddress, bool>> expression, CancellationToken cancellationToken = default);
}
