namespace ModaApp.Application.Features.ProductColors.Queries;

public record GetProductColorRequest : IRequest<OperationResult<GetProductColorResponse?>>
{
    public int Id { get; init; }
}
