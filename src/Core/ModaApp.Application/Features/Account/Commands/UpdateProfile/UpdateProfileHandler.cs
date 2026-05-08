using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Account.Commands;

public sealed class UpdateProfileHandler(IUserRepository userRepository, IUnitOfWork uow)
    : IRequestHandler<UpdateProfileRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindAsync(request.UserId, cancellationToken);
        if (user is null)
            return ErrorModel.Create("UserNotFound", "کاربر یافت نشد");

        user.UpdateOwnProfile(request.FirstName?.Trim(), request.LastName?.Trim(), request.Gender);
        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
