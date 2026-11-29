namespace Workify.Utils.Exceptions;

public class RequestValidationException(IDictionary<string, string[]> errors) : Exception("Request validation failed")
{
    public IDictionary<string, string[]> Errors { get; } = errors;

    public override string ToString()
    {
        return string.Join(", ", Errors);
    }
}