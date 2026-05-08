using ModaApp.Application.Common.Contracts;
using ModaApp.Common.Utilities;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class ResetPasswordWithOtpHandler(IUserRepository userRepository, ISmsService smsService, IEmailService emailService, IUnitOfWork uow)
    : IRequestHandler<ResetPasswordWithOtpRequest, OperationResult>
{
    public async Task<OperationResult> Handle(ResetPasswordWithOtpRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByUserNameAsync(request.UserName, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربری با این نام کاربری یافت نشد");

        bool otpOk;
        if (request.Channel == ForgetPasswordOptionType.Message)
        {
            if (string.IsNullOrEmpty(user.PhoneNumber))
                return ErrorModel.Create("NoPhone", "شماره موبایل ثبت نشده است");
            otpOk = await smsService.VerifyTokenAsync(request.Otp, user.PhoneNumber);
        }
        else
        {
            if (string.IsNullOrEmpty(user.Email))
                return ErrorModel.Create("NoEmail", "ایمیل ثبت نشده است");
            otpOk = await emailService.VerifyTokenAsync(request.Otp, user.Email);
        }

        if (!otpOk)
            return ErrorModel.Create("InvalidOtp", "کد تایید نامعتبر یا منقضی است");

        user.SetPasswordHash(SecurityUtility.GetSha256Hash(request.NewPassword));
        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
