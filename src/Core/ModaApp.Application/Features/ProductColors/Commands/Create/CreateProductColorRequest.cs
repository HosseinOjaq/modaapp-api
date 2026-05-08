namespace ModaApp.Application.Features.ProductColors.Commands;

public record CreateProductColorRequest : IRequest<OperationResult<CreateProductColorResponse>>
{
    public string Title { get; init; } = default!;
}
