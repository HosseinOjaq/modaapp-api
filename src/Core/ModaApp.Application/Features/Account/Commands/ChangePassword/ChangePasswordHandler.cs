using ModaApp.Application.Common.Contracts;
using ModaApp.Common.Utilities;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class ChangePasswordHandler(IUserRepository userRepository, IUnitOfWork uow)
    : IRequestHandler<ChangePasswordRequest, OperationResult>
{
    public async Task<OperationResult> Handle(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var existing = await userRepository.FindAsync(request.UserId, cancellationToken);
        if (existing is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        var currentHash = SecurityUtility.GetSha256Hash(request.CurrentPassword);
        var verified = await userRepository.FindByUserNamePasswordAsync(existing.UserName, currentHash, cancellationToken);
        if (verified is null)
            return ErrorModel.Create("WrongPassword", "رمز عبور فعلی نادرست است");

        verified.SetPasswordHash(SecurityUtility.GetSha256Hash(request.NewPassword));
        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
