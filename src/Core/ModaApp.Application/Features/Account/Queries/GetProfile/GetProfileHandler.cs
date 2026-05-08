using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Queries;

public sealed class GetProfileHandler(IUserRepository userRepository)
    : IRequestHandler<GetProfileRequest, OperationResult<ProfileResponse>>
{
    public async Task<OperationResult<ProfileResponse>> Handle(GetProfileRequest request, CancellationToken cancellationToken)
    {
        var u = await userRepository.FindAsync(request.UserId, cancellationToken);
        if (u is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        return new ProfileResponse
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            EmailConfirmed = u.EmailConfirmed,
            PhoneNumber = u.PhoneNumber,
            PhoneNumberConfirmed = u.PhoneNumberConfirmed,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Gender = u.Gender
        };
    }
}
