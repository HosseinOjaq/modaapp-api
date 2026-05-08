using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Models.Dtos;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Queries;

public sealed class GetForgetPasswordOptionsHandler(IUserRepository userRepository, IAccountingService accountingService)
    : IRequestHandler<GetForgetPasswordOptionsRequest, OperationResult<List<ForgetPasswordOptionDto>>>
{
    public async Task<OperationResult<List<ForgetPasswordOptionDto>>> Handle(GetForgetPasswordOptionsRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByUserNameAsync(request.UserName, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربری با این نام کاربری یافت نشد");

        var options = accountingService.GetForgetPasswordOptionsByUser(user);
        if (options.Count == 0)
            return ErrorModel.Create("NoRecoveryOptions", "روی بازیابی رمز از طریق پیامک یا ایمیل تنظیم نشده است");

        return options;
    }
}
