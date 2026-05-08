using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Users.Queries;

public sealed class GetUserForAdminHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserForAdminRequest, OperationResult<AdminUserDetailsResponse>>
{
    public async Task<OperationResult<AdminUserDetailsResponse>> Handle(GetUserForAdminRequest request, CancellationToken cancellationToken)
    {
        var u = await userRepository.FindAsync(request.Id, cancellationToken);
        if (u is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        return new AdminUserDetailsResponse
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            EmailConfirmed = u.EmailConfirmed,
            PhoneNumber = u.PhoneNumber,
            PhoneNumberConfirmed = u.PhoneNumberConfirmed,
            LoginPermission = u.LoginPermission,
            IsActive = u.IsActive,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Gender = u.Gender,
            EconomicCode = u.EconomicCode,
            LastLoginDateOnUtc = u.LastLoginDateOnUtc
        };
    }
}
