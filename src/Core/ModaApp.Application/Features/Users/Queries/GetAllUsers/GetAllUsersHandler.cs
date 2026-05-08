using ModaApp.Domain.Dtos.Users;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Users.Queries;

public sealed class GetAllUsersHandler(IUserRepository userRepository)
    : IRequestHandler<GetAllUsersRequest, OperationResult<PagedResult<AdminUserListItemResponse>>>
{
    public async Task<OperationResult<PagedResult<AdminUserListItemResponse>>> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllUserRequestDto
        {
            UserName = request.UserName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            IsActive = request.IsActive,
            Pagination = request.Pagination
        };
        var page = await userRepository.GetAllAsync(dto);
        var items = page.Items.Select(u => new AdminUserListItemResponse(
            u.Id,
            u.UserName,
            u.Email,
            u.PhoneNumber,
            u.FirstName,
            u.LastName,
            u.IsActive,
            u.LoginPermission,
            u.EmailConfirmed,
            u.PhoneNumberConfirmed)).ToList();
        return PagedResult<AdminUserListItemResponse>.Create(items, page);
    }
}
