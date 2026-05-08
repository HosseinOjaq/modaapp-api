namespace ModaApp.Domain.Configuration.Email;

public sealed class EmailTokenProviderConfiguration
{
    public int MinNumber { get; set; }
    public int MaxNumber { get; set; }
    public int Duration { get; set; }
    public int DigitCount { get; set; }
}
