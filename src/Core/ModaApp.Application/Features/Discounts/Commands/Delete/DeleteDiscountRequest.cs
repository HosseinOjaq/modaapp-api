namespace ModaApp.Application.Features.Discounts.Commands;

public record DeleteDiscountRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
