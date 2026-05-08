namespace ModaApp.Application.Features.Brands.Queries;

public record GetBrandRequest : IRequest<OperationResult<GetBrandResponse?>>
{
    public int Id { get; init; }
}
