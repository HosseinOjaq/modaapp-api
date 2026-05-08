namespace ModaApp.Domain.Entities;

public class PageVisit
{
    public int Id { get; private set; }
    public string? IPAddress { get; private set; }
    public string? PageUrl { get; private set; }
    public DateTime VisitDate { get; private set; }

    public static PageVisit Create(string? ipAddress, string? pageUrl)
        => new()
        {
            IPAddress = ipAddress,
            PageUrl = pageUrl,
            VisitDate = DateTime.UtcNow
        };

    public void Update(string? ipAddress, string? pageUrl)
    {
        IPAddress = ipAddress;
        PageUrl = pageUrl;
    }
}
