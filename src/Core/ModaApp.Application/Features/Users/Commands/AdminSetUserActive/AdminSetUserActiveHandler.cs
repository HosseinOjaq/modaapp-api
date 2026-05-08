using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Users.Commands;

public sealed class AdminSetUserActiveHandler(IUserRepository userRepository, IUnitOfWork uow)
    : IRequestHandler<AdminSetUserActiveRequest, OperationResult>
{
    public async Task<OperationResult> Handle(AdminSetUserActiveRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindAsync(request.Id, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        user.SetActive(request.IsActive);
        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
