using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.UserAddresses;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class UserAddressRepository(ModaAppDbContext context) : IUserAddressRepository
{
    public async Task<PagedResult<UserAddress>> GetAllAsync(GetAllUserAddressRequestDto request)
    {
        var query = context.UserAddress.AsQueryable();

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<UserAddress?> FindAsync(int id)
        => await context.UserAddress.FindAsync(id);

    public void Add(UserAddress entity) => context.UserAddress.Add(entity);

    public void Delete(UserAddress entity) => context.UserAddress.Remove(entity);

    public async Task<UserAddress?> GetAsNoTrackingAsync(int id)
        => await context.UserAddress.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<UserAddress, bool>> expression, CancellationToken cancellationToken = default)
        => await context.UserAddress.AnyAsync(expression, cancellationToken);
}
