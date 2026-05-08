using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Payments.Queries;

public sealed class GetPaymentHandler(IPaymentRepository repository)
    : IRequestHandler<GetPaymentRequest, OperationResult<GetPaymentResponse?>>
{
    public async Task<OperationResult<GetPaymentResponse?>> Handle(GetPaymentRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.PaymentNotFound);

        return new GetPaymentResponse
        {
            Id = entity.Id,
            Authority = entity.Authority,
            OrderId = entity.OrderId,
            Date = entity.Date,
            StatusCode = entity.StatusCode,
            Status = entity.Status,
            RefrencID = entity.RefrencID,
            Price = entity.Price
        };
    }
}
