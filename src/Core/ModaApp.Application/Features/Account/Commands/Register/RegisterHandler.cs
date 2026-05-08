using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Models.Dtos;
using ModaApp.Application.Models.Services;
using ModaApp.Common.Utilities;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class RegisterHandler(IUserRepository userRepository, IRoleRepository roleRepository, IAccountingService accountingService, IUnitOfWork uow)
    : IRequestHandler<RegisterRequest, OperationResult<AuthenticationResponse>>
{
    private const string CustomerRoleTitle = "مشتری";

    public async Task<OperationResult<AuthenticationResponse>> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (await userRepository.VerifyRepeatEmailAsync(request.Email))
            return ErrorModel.Create("DuplicateEmail", "این ایمیل قبلاً ثبت شده است");

        if (await userRepository.VerifyRepeatPhoneAsync(request.PhoneNumber))
            return ErrorModel.Create("DuplicatePhone", "این شماره موبایل قبلاً ثبت شده است");

        if (await userRepository.FindByUserNameAsync(request.UserName, cancellationToken) is not null)
            return ErrorModel.Create("DuplicateUserName", "این نام کاربری قبلاً انتخاب شده است");

        var customerRole = await roleRepository.GetByTitleAsync(CustomerRoleTitle, cancellationToken);
        if (customerRole is null)
            return ErrorModel.Create("RoleMissing", "نقش مشتری در سیستم تعریف نشده است");

        var hash = SecurityUtility.GetSha256Hash(request.Password);
        var stamp = Guid.NewGuid().ToString();
        var user = User.Create(
                request.Email.Trim(),
                request.Gender,
                request.UserName.Trim(),
                request.FirstName.Trim(),
                request.LastName.Trim(),
                request.PhoneNumber.Trim(),
                hash,
                stamp)
            .SetUserRoles([UserRole.Create(0, customerRole.Id)]);

        userRepository.Add(user);
        var save = await uow.SaveChangesAsync(cancellationToken);
        if (!save.IsSuccess)
            return OperationResult<AuthenticationResponse>.Fail();

        var session = await accountingService.CreateSessionAsync(user, cancellationToken);
        if (!session.IsSuccess || session.Result is null)
            return ErrorModel.Create("TokenError", "صدور توکن با خطا مواجه شد");

        var t = session.Result;
        return new AuthenticationResponse(t.AccessToken, t.RefreshToken, t.TokenType, t.ExpiresIn);
    }
}
