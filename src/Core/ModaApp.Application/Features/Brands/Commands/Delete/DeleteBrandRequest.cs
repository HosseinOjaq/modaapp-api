namespace ModaApp.Application.Features.Brands.Commands;

public record DeleteBrandRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
