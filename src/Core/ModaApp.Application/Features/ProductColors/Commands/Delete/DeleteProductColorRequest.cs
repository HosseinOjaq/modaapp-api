namespace ModaApp.Application.Features.ProductColors.Commands;

public record DeleteProductColorRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
