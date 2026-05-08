using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminUpdateUserHandler(IUserRepository userRepository, IUnitOfWork uow)
    : IRequestHandler<AdminUpdateUserRequest, OperationResult>
{
    public async Task<OperationResult> Handle(AdminUpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindAsync(request.Id, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        user.UpdateAdmin(
            request.FirstName?.Trim(),
            request.LastName?.Trim(),
            string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            request.EmailConfirmed,
            request.PhoneNumberConfirmed,
            request.LoginPermission,
            request.IsActive,
            string.IsNullOrWhiteSpace(request.EconomicCode) ? null : request.EconomicCode.Trim());

        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
