using ModaApp.Application.Common.Contracts;
using ModaApp.Common.Utilities;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminResetUserPasswordHandler(IUserRepository userRepository, IUnitOfWork uow)
    : IRequestHandler<AdminResetUserPasswordRequest, OperationResult>
{
    public async Task<OperationResult> Handle(AdminResetUserPasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindAsync(request.Id, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        user.SetPasswordHash(SecurityUtility.GetSha256Hash(request.NewPassword));
        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
