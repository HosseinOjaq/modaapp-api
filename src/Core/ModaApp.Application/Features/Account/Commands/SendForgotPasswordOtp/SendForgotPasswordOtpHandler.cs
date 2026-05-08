using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class SendForgotPasswordOtpHandler(IUserRepository userRepository, IAccountingService accountingService)
    : IRequestHandler<SendForgotPasswordOtpRequest, OperationResult>
{
    public async Task<OperationResult> Handle(SendForgotPasswordOtpRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByUserNameAsync(request.UserName, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربری با این نام کاربری یافت نشد");

        var allowed = accountingService.GetForgetPasswordOptionsByUser(user)
            .Any(o => o.OptionType == request.Channel);
        if (!allowed)
            return ErrorModel.Create("InvalidChannel", "کانال انتخاب‌شده برای این کاربر در دسترس نیست");

        if (request.Channel == ForgetPasswordOptionType.Message)
        {
            if (string.IsNullOrEmpty(user.PhoneNumber))
                return ErrorModel.Create("NoPhone", "شماره موبایل ثبت نشده است");
            var r = await accountingService.SendActivationCodeToPhoneAsync(user.PhoneNumber);
            return r.SuccessSent ? OperationResult.Success() : r.Message ?? ErrorModel.Create("SmsError", "ارسال پیامک ناموفق بود");
        }

        if (string.IsNullOrEmpty(user.Email))
            return ErrorModel.Create("NoEmail", "ایمیل ثبت نشده است");

        var emailResult = await accountingService.SendActivationCodeToEmailAsync(user.Email);
        return emailResult.SuccessSent ? OperationResult.Success() : emailResult.Message ?? ErrorModel.Create("EmailError", "ارسال ایمیل ناموفق بود");
    }
}
