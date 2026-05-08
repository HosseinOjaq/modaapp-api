namespace ModaApp.Domain.Entities;

public class ProductFile
{
    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public string FileName { get; private set; } = default!;
    public bool MainPicture { get; private set; }

    public Product Product { get; private set; } = default!;

    public static ProductFile Create(int productId, string fileName, bool mainPicture)
        => new()
        {
            ProductId = productId,
            FileName = fileName,
            MainPicture = mainPicture
        };

    public void Update(string fileName, bool mainPicture)
    {
        FileName = fileName;
        MainPicture = mainPicture;
    }
}
