namespace ModaApp.Application.Features.ProductColors.Commands;

public record UpdateProductColorRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
}
