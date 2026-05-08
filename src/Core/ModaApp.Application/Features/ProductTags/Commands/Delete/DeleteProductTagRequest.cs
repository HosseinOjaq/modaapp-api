namespace ModaApp.Application.Features.ProductTags.Commands;

/// <summary>
/// اتصال برچسب به محصول را با شناسهٔ ردیف حذف می‌کند؛ برای تعویض برچسب، ابتدا حذف و سپس ایجاد کنید.
/// </summary>
public record DeleteProductTagRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
