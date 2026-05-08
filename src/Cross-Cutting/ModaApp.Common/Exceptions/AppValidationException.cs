namespace ModaApp.Common.Exceptions;

public sealed class AppValidationException : Exception
{
    public AppValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = [];
    }

    public AppValidationException(IReadOnlyList<string> errors)
        : base(string.Join("; ", errors))
    {
        Errors = errors.Count > 0 ? errors : [];
    }

    public IReadOnlyList<string> Errors { get; }
}
