using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Users;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class UserRepository(ModaAppDbContext context) : IUserRepository
{
    public void Add(User user) => context.User.Add(user);

    public Task<bool> VerifyRepeatEmailAsync(string email)
        => context.User.AnyAsync(x => x.Email == email);

    public Task<bool> VerifyRepeatPhoneAsync(string phoneNumber)
        => context.User.AnyAsync(x => x.PhoneNumber == phoneNumber);

    public Task<bool> AnyAsync(Expression<Func<User, bool>> expression)
        => context.User.AnyAsync(expression);

    public async Task<User?> FindAsync(int userId, CancellationToken cancellationToken = default)
        => await context.User.FindAsync([userId], cancellationToken);

    public async Task<User?> FindByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        => await context.User.FirstOrDefaultAsync(x => x.UserName == userName, cancellationToken);

    public async Task<User?> FindByUserNamePasswordAsync(string userName, string hashPassword, CancellationToken cancellationToken = default)
        => await context.User.FirstOrDefaultAsync(x => x.UserName == userName && x.PasswordHash == hashPassword, cancellationToken);

    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.User.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public async Task<User?> FindByPhoneAsync(string phoneNumber, CancellationToken cancellationToken = default)
        => await context.User.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);

    public async Task<PagedResult<User>> GetAllAsync(GetAllUserRequestDto request)
    {
        var query = context.User.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.UserName))
            query = query.Where(x => x.UserName.Contains(request.UserName));

        if (!string.IsNullOrWhiteSpace(request.Email))
            query = query.Where(x => x.Email != null && x.Email.Contains(request.Email));

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            query = query.Where(x => x.PhoneNumber != null && x.PhoneNumber.Contains(request.PhoneNumber));

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }
}
