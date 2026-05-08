using ModaApp.Domain.Dtos.Payments;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Payments.Queries;

public sealed class GetAllPaymentHandler(IPaymentRepository repository)
    : IRequestHandler<GetAllPaymentRequest, OperationResult<PagedResult<GetAllPaymentResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllPaymentResponse>>> Handle(GetAllPaymentRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllPaymentRequestDto
        {
            OrderId = request.OrderId,
            Status = request.Status,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllPaymentResponse
        {
            Id = x.Id,
            Authority = x.Authority,
            OrderId = x.OrderId,
            Date = x.Date,
            StatusCode = x.StatusCode,
            Status = x.Status,
            RefrencID = x.RefrencID,
            Price = x.Price
        }).ToList();

        return PagedResult<GetAllPaymentResponse>.Create(items, page);
    }
}
